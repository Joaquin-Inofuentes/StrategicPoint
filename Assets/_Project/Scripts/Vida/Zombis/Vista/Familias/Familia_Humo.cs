using UnityEngine;

namespace SP.Vida.Plaga
{
    public static class VistaHumo
    {
        static readonly Color Piel = new Color(0.38f, 0.37f, 0.36f), Ropa = new Color(0.14f, 0.13f, 0.13f), Brasa = new Color(1f, 0.45f, 0.1f);

        public static CuerpoPlaga Armar(FichaZombi f, Transform padre)
        {
            switch (f.Ataque)
            {
                case 7: return Asfixiante(f, padre);
                case 8: return Cenizo(f, padre);
                case 9: return Oxidador(f, padre);
                case 10: return Miasma(f, padre);
                default:
                {
                    // Fumigeno: tres chimeneas que le salen de la espalda.
                    var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 1.15f);
                    c.Estilo = EstiloDeGolpe.Rugir;
                    var hierro = c.Color_("hollin", new Color(0.1f, 0.1f, 0.11f), 0.4f);
                    for (int i = 0; i < 3; i++)
                    {
                        float x = (i - 1) * c.AnchoHombros * 0.36f, alto = c.Alto * (0.3f - 0.05f * Mathf.Abs(i - 1));
                        c.Pieza(c.Pecho, CuerpoPlaga.Cono(c.Grosor * 0.55f, c.Grosor * 0.75f, alto, 8), hierro, new Vector3(x, c.LargoTorso * 0.45f + alto * 0.35f, -c.Grosor * 1.4f), new Vector3(-12f, 0f, -(i - 1) * 12f));
                        c.Senal(c.Pecho, CuerpoPlaga.Aro(c.Grosor * 0.7f, 0.04f), Brasa, new Vector3(x * 1.25f, c.LargoTorso * 0.45f + alto * 0.86f, -c.Grosor * 1.4f - alto * 0.16f), new Vector3(-12f, 0f, -(i - 1) * 12f));
                    }
                    var humo = new Transform[4];
                    for (int i = 0; i < humo.Length; i++)
                    {
                        humo[i] = c.Hueso(c.Pecho, "Humo" + i, new Vector3(0f, c.LargoTorso * 0.5f + c.Alto * 0.3f, -c.Grosor * 2f));
                        c.Pieza(humo[i], CuerpoPlaga.Esfera(c.Grosor * 0.55f), c.Color_("humo", new Color(0.55f, 0.55f, 0.57f), 0.05f), Vector3.zero);
                    }
                    c.Extras.Add((b, clip, t, m) =>
                    {
                        for (int i = 0; i < humo.Length; i++)
                        {
                            float k = Mathf.Repeat(t * 0.5f + i * 0.25f, 1f);
                            humo[i].localPosition += new Vector3(Mathf.Sin(i * 2f + t) * 0.12f * k, k * 0.55f, -0.1f * k);
                            humo[i].localScale = Vector3.one * (clip == Vida.Clips.Morir ? 0.01f : 0.35f + 0.9f * k);
                        }
                    });
                    c.ClipPropioFn = (b, t) => { float g = Mathf.Sin(t * 2.4f); CuerpoPlaga.Girar(b.Pecho, 14f * g); CuerpoPlaga.Girar(b.Cabeza, 18f * g, 0f, 10f * Mathf.Sin(t * 9f)); var bb = (CuerpoPlagaBipedo)b; CuerpoPlaga.Girar(bb.Brazos[1].Cadera, -60f - 20f * g); CuerpoPlaga.Girar(bb.Brazos[1].Rodilla, -80f); };
                    return c;
                }
            }
        }

        static readonly Color Azufre = new Color(0.86f, 0.82f, 0.22f), Herrumbre = new Color(0.46f, 0.2f, 0.07f), Violeta = new Color(0.66f, 0.3f, 0.85f);

        // 0 antes del golpe, 1 al final del aviso, vuelve a 0 en la recuperacion: para las piezas que acompanan el ataque.
        static float Carga(CuerpoPlaga c, string clip, float t) =>
            clip != Vida.Clips.Atacar ? 0f : Mathf.Clamp01(t / Mathf.Max(0.05f, c.Aviso)) * (1f - Mathf.Clamp01((t - c.Aviso - CuerpoPlaga.SegundosDeGolpe) / CuerpoPlaga.SegundosDeRecuperacion));

        // Asfixiante: escualido, con dos bofes enormes hinchandose a los costados y mangueras que suben a la boca.
        static CuerpoPlaga Asfixiante(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 0.75f);
            c.Estilo = EstiloDeGolpe.Escupir;
            var bofe = c.Color_("bofe", new Color(0.5f, 0.27f, 0.31f), 0.55f);
            var hierro = c.Color_("hollin", new Color(0.1f, 0.1f, 0.11f), 0.4f);
            float r = c.Alto * 0.135f, g = c.Grosor;
            var pulmones = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                float lado = i == 0 ? -1f : 1f;
                var p = pulmones[i] = c.Hueso(c.Pecho, "Pulmon" + i, new Vector3(lado * (c.AnchoHombros * 0.5f + r * 0.95f), c.LargoTorso * 0.05f, -g * 1.1f), new Vector3(0f, 0f, lado * 14f));
                c.Pieza(p, CuerpoPlaga.Esfera(r), bofe, Vector3.zero, null, new Vector3(0.95f, 1.35f, 0.85f));
                c.Pieza(p, CuerpoPlaga.Esfera(r * 0.6f), bofe, new Vector3(lado * r * 0.25f, -r * 1.25f, 0f));
                for (int k = -1; k <= 1; k++)
                    c.Pieza(p, CuerpoPlaga.Aro(r * (k == 0 ? 0.99f : 0.82f), r * 0.09f), c.Oscuro, new Vector3(0f, k * r * 0.65f, 0f), new Vector3(k * 8f, 0f, lado * 6f), new Vector3(1f, 1f, 0.9f));
                c.Senal(p, CuerpoPlaga.Esfera(r * 0.2f), Azufre, new Vector3(lado * r * 0.3f, r * 0.45f, r * 0.72f));
                // Manguera corrugada del bofe a la boca.
                Vector3 a = new Vector3(lado * (c.AnchoHombros * 0.5f + r * 0.6f), c.LargoTorso * 0.05f + r * 1.2f, -g), b = new Vector3(lado * g * 0.5f, c.LargoTorso * 0.62f, g * 2.2f);
                for (int k = 0; k < 6; k++)
                {
                    float u = (k + 0.5f) / 6f;
                    var q = Vector3.Lerp(a, b, u) + Vector3.up * (Mathf.Sin(u * Mathf.PI) * r * 0.7f);
                    c.Pieza(c.Pecho, CuerpoPlaga.Esfera(g * 0.36f), k % 2 == 0 ? hierro : bofe, q);
                }
            }
            float rc = c.RadioCabeza;
            c.Pieza(c.Cabeza, CuerpoPlaga.Cono(rc * 0.75f, rc * 0.45f, rc * 1.1f, 8), hierro, new Vector3(0f, rc * 0.3f, rc * 1.25f), new Vector3(100f, 0f, 0f));
            c.Senal(c.Cabeza, CuerpoPlaga.Aro(rc * 0.62f, rc * 0.16f), Azufre, new Vector3(0f, rc * 0.2f, rc * 1.85f), new Vector3(100f, 0f, 0f));
            for (int k = 0; k < 4; k++) c.Pieza(c.Columna, CuerpoPlaga.Caja(c.AnchoHombros * (0.75f - 0.07f * k), g * 0.22f, g * 1.9f), c.Hueso_, new Vector3(0f, c.LargoTorso * (0.1f + 0.12f * k), 0f));
            c.Extras.Add((b, clip, t, m) =>
            {
                float carga = Carga(b, clip, t), ritmo = clip == b.Ficha.ClipPropio ? 5f : 2.2f;
                float inflar = clip == Vida.Clips.Morir ? 1f - 0.5f * Mathf.Clamp01(t / CuerpoPlaga.SegundosDeMuerte) : 1f + 0.12f * Mathf.Sin(t * ritmo) + 0.4f * carga;
                for (int i = 0; i < 2; i++) pulmones[i].localScale = new Vector3(inflar, 1f + (inflar - 1f) * 0.5f, inflar);
            });
            // Ahogo: las dos manos al cuello, tironeando hacia afuera, y la cabeza que busca aire.
            c.ClipPropioFn = (b, t) =>
            {
                var bb = (CuerpoPlagaBipedo)b;
                float s = Mathf.Sin(t * 5f);
                for (int i = 0; i < 2; i++)
                {
                    float lado = i == 0 ? -1f : 1f;
                    CuerpoPlaga.Girar(bb.Brazos[i].Cadera, -55f, 0f, lado * (-12f + 26f * s));
                    CuerpoPlaga.Girar(bb.Brazos[i].Rodilla, -105f + 20f * s, 0f, -lado * 30f);
                }
                CuerpoPlaga.Girar(b.Cabeza, -28f + 24f * Mathf.Cos(t * 5f), 20f * Mathf.Sin(t * 2.5f));
                CuerpoPlaga.Girar(b.Columna, 9f * Mathf.Cos(t * 5f));
            };
            return c;
        }

        // Cenizo: sabueso de brasas con un penacho alto de ceniza que le sale del anca.
        static CuerpoPlaga Cenizo(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaCuadrupedo.Armar(f, padre, Piel, Ropa, 1.1f);
            c.Estilo = EstiloDeGolpe.Embestir;
            var ceniza = c.Color_("humo", new Color(0.55f, 0.55f, 0.57f), 0.05f);
            var hollin = c.Color_("hollin", new Color(0.1f, 0.1f, 0.11f), 0.4f);
            float g = c.Grosor, H = c.Alto;
            // Grietas encendidas en el lomo y los flancos.
            for (int k = 0; k < 3; k++)
            {
                var h = k < 2 ? c.Columna : c.Pecho;
                float z = k < 2 ? c.Lomo * (0.12f + 0.28f * k) : c.Lomo * 0.2f;
                c.Senal(h, CuerpoPlaga.Caja(c.Ancho * 0.7f, g * 0.18f, g * 0.3f), Brasa, new Vector3(0f, g * (k < 2 ? 1.03f : 1.32f), z), new Vector3(0f, 25f - 25f * k, 0f));
                for (int s = -1; s <= 1; s += 2)
                    c.Senal(h, CuerpoPlaga.Caja(g * 0.14f, g * 1.3f, g * 0.22f), Brasa, new Vector3(s * c.Ancho * (k < 2 ? 0.51f : 0.59f), 0f, z), new Vector3(s * 20f, 0f, 0f));
            }
            // Crines de carbon en el cuello y la cruz.
            for (int k = 0; k < 5; k++)
                c.Pieza(c.Pecho, CuerpoPlaga.Cono(g * 0.3f, 0.005f, H * (0.22f - 0.025f * k), 5), hollin, new Vector3((k % 2 - 0.5f) * g * 0.5f, g * 1.5f, c.Lomo * (0.42f - 0.09f * k)), new Vector3(-35f, 0f, (k % 2 - 0.5f) * 30f));
            c.Senal(c.Mandibula, CuerpoPlaga.Caja(c.RadioCabeza, c.RadioCabeza * 0.2f, c.RadioCabeza * 1.2f), Brasa, new Vector3(0f, 0f, c.RadioCabeza * 0.45f));
            for (int s = -1; s <= 1; s += 2)
                c.Pieza(c.Cabeza, CuerpoPlaga.Cono(c.RadioCabeza * 0.35f, 0.005f, c.RadioCabeza * 2f, 5), hollin, new Vector3(s * c.RadioCabeza * 0.6f, c.RadioCabeza * 1.2f, -c.RadioCabeza * 0.2f), new Vector3(-50f, 0f, -s * 18f));
            // Penacho: sube desde el anca y se enrosca hacia adelante.
            var penacho = new Transform[7];
            for (int i = 0; i < penacho.Length; i++)
            {
                float u = i / 6f;
                penacho[i] = c.Hueso(c.Grupa, "Humo" + i, new Vector3(0f, g + H * 0.95f * Mathf.Sin(u * 1.9f), -g * 1.5f - H * 0.5f * Mathf.Sin(u * 2.6f) + H * 0.25f * u * u));
                float r = g * (0.55f + 1.35f * u);
                c.Pieza(penacho[i], CuerpoPlaga.Esfera(r), i % 3 == 0 ? hollin : ceniza, Vector3.zero);
                c.Pieza(penacho[i], CuerpoPlaga.Esfera(r * 0.55f), ceniza, new Vector3((i % 2 == 0 ? 1f : -1f) * r * 0.75f, r * 0.3f, -r * 0.3f));
                if (i < 3) c.Senal(penacho[i], CuerpoPlaga.Aro(r * 1.05f, r * 0.14f), Brasa, Vector3.zero);
            }
            c.Extras.Add((b, clip, t, m) =>
            {
                for (int i = 0; i < penacho.Length; i++)
                {
                    penacho[i].localPosition += new Vector3(Mathf.Sin(t * 3f - i * 0.8f) * 0.015f * i, Mathf.Sin(t * 4f + i) * 0.01f * i, 0f);
                    penacho[i].localScale = Vector3.one * (clip == Vida.Clips.Morir ? Mathf.Max(0.05f, 1f - t / CuerpoPlaga.SegundosDeMuerte) : 1f + 0.12f * Mathf.Sin(t * 5f - i));
                }
                // Galope durante la carga (el clip de ataque sigue mientras corre).
                if (clip != Vida.Clips.Atacar || t <= b.Aviso) return;
                var q = (CuerpoPlagaCuadrupedo)b;
                float corre = 1f - Mathf.Clamp01((t - b.Aviso - 1.2f) / 0.2f);
                for (int i = 0; i < 4; i++)
                {
                    float s = Mathf.Sin(t * 17f + (i < 2 ? 0f : 3f) + i % 2 * 0.6f) * corre;
                    CuerpoPlaga.Girar(q.Patas[i].Cadera, 40f * s);
                    CuerpoPlaga.Girar(q.Patas[i].Rodilla, (i < 2 ? 1f : -1f) * 25f * Mathf.Max(0f, s));
                }
            });
            // Escarba la ceniza con una mano, el hocico al piso, barriendo de lado a lado.
            c.ClipPropioFn = (b, t) =>
            {
                var q = (CuerpoPlagaCuadrupedo)b;
                float s = Mathf.Sin(t * 8f), alzada = Mathf.Max(0f, s);
                CuerpoPlaga.Girar(q.Patas[0].Cadera, -20f - 35f * s);
                CuerpoPlaga.Girar(q.Patas[0].Rodilla, 65f * alzada);
                CuerpoPlaga.Girar(b.Cuello, 30f);
                CuerpoPlaga.Girar(b.Cabeza, 22f, 40f * Mathf.Sin(t * 2.1f));
                for (int i = 0; i < 3; i++) CuerpoPlaga.Girar(q.Cola[i], 20f * Mathf.Sin(t * 8f));
            };
            return c;
        }

        // Oxidador: un barril herrumbrado atravesado sobre los hombros y una tobera acampanada en el brazo derecho.
        static CuerpoPlaga Oxidador(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 1.1f);
            c.Estilo = EstiloDeGolpe.Escupir;
            var oxido = c.Color_("herrumbre", Herrumbre, 0.12f);
            var hierro = c.Color_("hollin", new Color(0.1f, 0.1f, 0.11f), 0.4f);
            var naranja = new Color(1f, 0.55f, 0.15f);
            float g = c.Grosor, rb = c.Alto * 0.13f, largo = c.Alto * 0.8f;
            var centro = new Vector3(0f, c.LargoTorso * 0.5f + rb * 0.55f, -g * 1.2f - rb * 0.5f);
            var acostado = new Vector3(0f, 0f, 90f);
            c.Pieza(c.Pecho, CuerpoPlaga.Cono(rb, rb, largo, 12), oxido, centro, acostado);
            for (int k = -2; k <= 2; k++)
                c.Pieza(c.Pecho, CuerpoPlaga.Aro(rb * 1.02f, rb * 0.13f), k % 2 == 0 ? hierro : c.Hueso_, centro + Vector3.right * (k * largo * 0.23f), acostado);
            for (int s = -1; s <= 1; s += 2)
            {
                c.Senal(c.Pecho, CuerpoPlaga.Aro(rb * 0.55f, rb * 0.18f), naranja, centro + Vector3.right * (s * (largo * 0.5f + 0.01f)), acostado);
                c.Pieza(c.Pecho, CuerpoPlaga.Caja(g * 0.4f, c.LargoTorso * 0.7f, g * 0.3f), hierro, new Vector3(s * c.AnchoHombros * 0.25f, c.LargoTorso * 0.2f, g * 0.95f), new Vector3(0f, 0f, s * 16f));
            }
            // Costras de oxido que caen del barril.
            for (int k = 0; k < 9; k++)
            {
                float a = k * 2.4f, x = (k / 8f - 0.5f) * largo * 0.9f;
                c.Pieza(c.Pecho, CuerpoPlaga.Caja(g * 0.55f, g * 0.2f, g * 0.45f), k % 3 == 0 ? c.Oscuro : oxido, centro + new Vector3(x, Mathf.Cos(a) * rb, Mathf.Sin(a) * rb), new Vector3(a * Mathf.Rad2Deg, k * 31f, 0f));
            }
            var antebrazo = c.Brazos[1].Rodilla;
            float lb = c.LargoBrazo * 0.5f;
            c.Pieza(antebrazo, CuerpoPlaga.Cono(g * 0.85f, g * 0.7f, lb, 10), oxido, new Vector3(0f, -lb * 0.6f, 0f));
            c.Pieza(antebrazo, CuerpoPlaga.Cono(g * 2.3f, g * 0.6f, lb * 1.1f, 12), hierro, new Vector3(0f, -lb * 1.45f, 0f));
            c.Senal(antebrazo, CuerpoPlaga.Aro(g * 2.3f, g * 0.25f), naranja, new Vector3(0f, -lb * 2f, 0f));
            for (int k = 0; k < 5; k++)
            {
                float u = (k + 0.5f) / 5f;
                c.Pieza(c.Pecho, CuerpoPlaga.Esfera(g * 0.36f), k % 2 == 0 ? hierro : oxido, Vector3.Lerp(centro + new Vector3(largo * 0.38f, -rb, 0f), new Vector3(c.AnchoHombros * 0.7f, 0f, g), u) + Vector3.right * (Mathf.Sin(u * Mathf.PI) * g * 1.4f));
            }
            float rc = c.RadioCabeza;
            c.Pieza(c.Cabeza, CuerpoPlaga.Cono(rc * 1.15f, rc * 0.8f, rc * 0.8f, 8), oxido, new Vector3(0f, rc * 1.55f, 0f));
            c.Extras.Add((b, clip, t, m) =>
            {
                // Muerto queda acostado sobre el barril, no hundido en el piso.
                if (clip == Vida.Clips.Morir) { float k = Mathf.Clamp01(t / CuerpoPlaga.SegundosDeMuerte); b.Raiz.localPosition += Vector3.up * (rb * 1.3f * k * k); }
                float carga = Carga(b, clip, t);
                if (carga <= 0f) return;
                var bb = (CuerpoPlagaBipedo)b;
                CuerpoPlaga.Girar(bb.Brazos[1].Cadera, -112f * carga + Mathf.Sin(t * 40f) * 2f * carga);
            });
            // Golpea el barril con el puno para soltar la herrumbre: golpes secos y el cuerpo que se retuerce.
            c.ClipPropioFn = (b, t) =>
            {
                var bb = (CuerpoPlagaBipedo)b;
                float golpe = Mathf.Max(0f, Mathf.Sin(t * 7f)); golpe *= golpe * golpe;
                CuerpoPlaga.Girar(bb.Brazos[0].Cadera, -130f - 45f * golpe, 0f, -35f + 40f * golpe);
                CuerpoPlaga.Girar(bb.Brazos[0].Rodilla, -40f - 95f * golpe);
                CuerpoPlaga.Girar(b.Columna, 0f, 24f * Mathf.Sin(t * 1.75f), 7f * golpe);
                CuerpoPlaga.Girar(b.Cabeza, 14f * golpe, 0f, -22f * golpe);
                CuerpoPlaga.Girar(bb.Brazos[1].Cadera, 12f * Mathf.Sin(t * 1.75f));
            };
            return c;
        }

        // Miasma: achaparrado, bajo un gran sombrero de hongo con velo de podredumbre y un sahumerio en cada mano.
        static CuerpoPlaga Miasma(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 1.4f);
            c.Estilo = EstiloDeGolpe.Canalizar;
            var hongo = c.Color_("hongo", new Color(0.36f, 0.22f, 0.4f), 0.35f);
            var velo = c.Color_("humo", new Color(0.55f, 0.55f, 0.57f), 0.05f);
            var hierro = c.Color_("hollin", new Color(0.1f, 0.1f, 0.11f), 0.4f);
            float rc = c.RadioCabeza, R = c.Alto * 0.34f, g = c.Grosor;
            var sombrero = c.Hueso(c.Cabeza, "Sombrero", new Vector3(0f, rc * 1.6f, 0f), new Vector3(-6f, 0f, 0f));
            c.Pieza(sombrero, MallaDeCupula(R), hongo, Vector3.zero, null, new Vector3(1f, 0.72f, 1f));
            c.Pieza(sombrero, CuerpoPlaga.Cono(R * 0.45f, R * 0.98f, R * 0.2f, 14), velo, new Vector3(0f, -R * 0.1f, 0f));
            c.Pieza(sombrero, CuerpoPlaga.Aro(R, R * 0.09f), hongo, Vector3.zero);
            for (int k = 0; k < 11; k++)
            {
                float a = k * Mathf.PI * 2f / 11f;
                // El frente queda corto para que se vea la cara.
                float alto = c.Alto * (Mathf.Cos(a) > 0.7f ? 0.06f : 0.2f + 0.08f * (k % 3));
                var p = new Vector3(Mathf.Sin(a) * R * 0.94f, -alto * 0.5f, Mathf.Cos(a) * R * 0.94f);
                c.Pieza(sombrero, CuerpoPlaga.Cono(0.012f, g * 0.34f, alto, 4), velo, p, new Vector3(0f, a * Mathf.Rad2Deg, 0f));
                c.Pieza(sombrero, CuerpoPlaga.Esfera(g * 0.2f), hongo, p - Vector3.up * (alto * 0.5f));
            }
            for (int k = 0; k < 7; k++)
            {
                float a = k * 2.39996f, d = R * (0.2f + 0.1f * k);
                c.Senal(sombrero, CuerpoPlaga.Esfera(R * (0.14f - 0.01f * k)), Violeta, new Vector3(Mathf.Sin(a) * d, 0.72f * Mathf.Sqrt(Mathf.Max(0f, R * R - d * d)), Mathf.Cos(a) * d));
            }
            var sahumerios = new Transform[2];
            float cadena = c.Alto * 0.14f, rs = c.Alto * 0.065f;
            for (int i = 0; i < 2; i++)
            {
                var s = sahumerios[i] = c.Hueso(c.Brazos[i].Pie, "Sahumerio" + i, new Vector3(0f, -g * 0.6f, 0f));
                c.Pieza(s, CuerpoPlaga.Caja(0.025f, cadena, 0.025f), hierro, new Vector3(0f, -cadena * 0.5f, 0f));
                c.Pieza(s, CuerpoPlaga.Esfera(rs), hierro, new Vector3(0f, -cadena - rs * 0.8f, 0f));
                c.Senal(s, CuerpoPlaga.Aro(rs * 1.05f, rs * 0.25f), Violeta, new Vector3(0f, -cadena - rs * 0.8f, 0f));
                c.Pieza(s, CuerpoPlaga.Cono(rs * 0.6f, 0.005f, rs, 6), hierro, new Vector3(0f, -cadena + rs * 0.35f, 0f));
            }
            for (int k = 0; k < 5; k++)
                c.Senal(c.Columna, CuerpoPlaga.Esfera(g * (0.45f - 0.04f * k)), Violeta, new Vector3((k - 2) * g * 0.55f, c.LargoTorso * (0.12f + 0.11f * (k % 3)), g * 0.72f), null, new Vector3(1f, 1f, 0.55f));
            c.Extras.Add((b, clip, t, m) =>
            {
                float carga = Carga(b, clip, t);
                sombrero.localScale = new Vector3(1f + 0.18f * carga, 1f - 0.25f * carga, 1f + 0.18f * carga);
                if (clip == Vida.Clips.Morir) return;
                for (int i = 0; i < 2; i++) CuerpoPlaga.Girar(sahumerios[i], Mathf.Sin(t * 3.4f + i * 3f) * 18f, 0f, Mathf.Sin(t * 1.7f) * 30f);
            });
            // Sahuma: brazos abiertos, todo el cuerpo que se hamaca lento de un lado al otro.
            c.ClipPropioFn = (b, t) =>
            {
                var bb = (CuerpoPlagaBipedo)b;
                float s = Mathf.Sin(t * 1.7f);
                CuerpoPlaga.Girar(b.Columna, 0f, 0f, 19f * s);
                CuerpoPlaga.Girar(b.Cabeza, 0f, 0f, -26f * s);
                for (int i = 0; i < 2; i++)
                {
                    float lado = i == 0 ? -1f : 1f;
                    CuerpoPlaga.Girar(bb.Brazos[i].Cadera, -15f, 0f, lado * (62f + lado * 22f * Mathf.Cos(t * 1.7f)));
                    CuerpoPlaga.Girar(bb.Brazos[i].Rodilla, -20f);
                }
            };
            return c;
        }

        static Mesh MallaDeCupula(float radio) => SP.Enemigos.MallaProcedural.Cupula(radio, 14, 4);
    }
}
