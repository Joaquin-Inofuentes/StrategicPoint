using SP.Enemigos;
using UnityEngine;

namespace SP.Vida.Plaga
{
    // Emboscada: tierra, sarro, trampas, espinas y sombra. Colores compartidos con las otras familias (tope de materiales).
    public static class VistaEmboscada
    {
        static readonly Color Rosado = new Color(0.62f, 0.44f, 0.38f), Barro = new Color(0.2f, 0.12f, 0.08f);
        static readonly Color Palido = new Color(0.72f, 0.72f, 0.66f), Piedra = new Color(0.38f, 0.37f, 0.36f), Noche = new Color(0.14f, 0.13f, 0.13f);
        static readonly Color Musgo = new Color(0.45f, 0.55f, 0.28f), Monte = new Color(0.22f, 0.24f, 0.14f);
        static readonly Color Agua = new Color(0.60f, 0.95f, 1f), Ambar = new Color(0.9f, 0.62f, 0.15f), Sangre = new Color(0.85f, 0.05f, 0.22f);

        public static CuerpoPlaga Armar(FichaZombi f, Transform padre)
        {
            switch (f.Ataque)
            {
                case 51: return Topo(f, padre);
                case 52: return Geiser(f, padre);
                case 53: return Trampero(f, padre);
                case 54: return Espinero(f, padre);
                default: return Acechador(f, padre);
            }
        }

        // Gira de modo que el +Y de una malla apunte hacia 'dir'.
        static Vector3 Hacia(Vector3 dir) => Quaternion.FromToRotation(Vector3.up, dir.normalized).eulerAngles;

        static Material Hollin(CuerpoPlaga c) => c.Color_("hollin", new Color(0.1f, 0.1f, 0.11f), 0.4f);
        static Material Herrumbre(CuerpoPlaga c) => c.Color_("herrumbre", new Color(0.46f, 0.2f, 0.07f), 0.12f);

        // 51: topo ancho y rasante, hocico de barreno, dos palas enormes por manos y una quilla de roca en el lomo.
        static CuerpoPlaga Topo(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaCuadrupedo.Armar(f, padre, Rosado, Barro, 1.3f);
            c.Estilo = EstiloDeGolpe.Pisoton;
            float r = c.RadioCabeza, g = c.Grosor, H = c.Alto;
            var roca = Herrumbre(c);
            // Barreno: tres conos escalonados con aros.
            float z = r * 1.4f;
            for (int i = 0; i < 3; i++)
            {
                float largo = r * (1.15f - 0.18f * i), ancho = r * (0.85f - 0.25f * i);
                c.Pieza(c.Cabeza, CuerpoPlaga.Cono(ancho, ancho * 0.62f, largo, 8), i % 2 == 0 ? roca : c.Hueso_, new Vector3(0f, 0f, z + largo * 0.5f), new Vector3(90f, i * 22f, 0f));
                c.Pieza(c.Cabeza, CuerpoPlaga.Aro(ancho * 0.95f, r * 0.13f), c.Oscuro, new Vector3(0f, 0f, z + 0.02f), new Vector3(90f, 0f, 0f));
                z += largo;
            }
            var punta = c.Senal(c.Cabeza, CuerpoPlaga.Cono(r * 0.22f, 0.004f, r * 0.8f, 6), Ambar, new Vector3(0f, 0f, z + r * 0.38f), new Vector3(90f, 0f, 0f));
            for (int i = 0; i < 2; i++)
            {
                float lado = i == 0 ? -1f : 1f;
                var mano = c.Patas[i].Pie;
                c.Pieza(mano, CuerpoPlaga.Caja(H * 0.36f, c.AltoDePie * 1.6f, H * 0.3f), c.Piel, new Vector3(lado * H * 0.13f, -c.AltoDePie * 0.2f, H * 0.1f), new Vector3(0f, lado * 18f, 0f));
                for (int k = 0; k < 4; k++)
                    c.Pieza(mano, CuerpoPlaga.Cono(H * 0.04f, 0.004f, H * (0.32f - 0.03f * k), 5), c.Hueso_,
                        new Vector3(lado * H * (0.02f + 0.09f * k), H * 0.005f, H * (0.36f - 0.035f * k)), Hacia(new Vector3(lado * 0.18f * k, -0.05f, 1f)));
                // Paleta del hombro: se ve de frente como una pala levantada.
                c.Pieza(c.Pecho, CuerpoPlaga.Caja(g * 0.5f, H * 0.34f, H * 0.28f), roca, new Vector3(lado * c.Ancho * 0.66f, g * 1.3f, c.Lomo * 0.2f), new Vector3(-18f, 0f, -lado * 32f));
            }
            // Quilla de lajas: alta en la cruz y baja hacia el anca.
            for (int i = 0; i < 5; i++)
            {
                var hueso = i < 2 ? c.Pecho : c.Columna;
                float zz = i < 2 ? c.Lomo * (0.24f - 0.22f * i) : c.Lomo * (0.46f - 0.19f * (i - 2));
                float alto = H * (0.5f - 0.075f * i);
                c.Pieza(hueso, CuerpoPlaga.Cono(g * 0.75f, 0.01f, alto, 4), i % 2 == 0 ? roca : Hollin(c), new Vector3(0f, g + alto * 0.45f, zz), new Vector3(-30f, 45f, 0f), new Vector3(0.45f, 1f, 1.1f));
            }
            c.Extras.Add((b, clip, t, m) =>
            {
                if (clip != Vida.Clips.Atacar) return;
                var q = (CuerpoPlagaCuadrupedo)b;
                float k = Mathf.Clamp01(t / b.Aviso), pala = Mathf.Sin(t * 26f) * k;
                CuerpoPlaga.Girar(q.Columna, 20f * k);
                CuerpoPlaga.Girar(q.Cabeza, 34f * k, 10f * pala);
                for (int i = 0; i < 2; i++) CuerpoPlaga.Girar(q.Patas[i].Cadera, (i == 0 ? 38f : -38f) * pala);
                punta.transform.localScale = Vector3.one * (1f + 0.35f * Mathf.Abs(pala));
            });
            // Se para sobre las patas traseras a tantear el aire, braceando, y vuelve a caer de manos.
            c.ClipPropioFn = (b, t) =>
            {
                var q = (CuerpoPlagaCuadrupedo)b;
                float ciclo = Mathf.Repeat(t / 2.4f, 1f);
                float sube = ciclo < 0.3f ? CuerpoPlaga.Suave(ciclo / 0.3f) : ciclo < 0.7f ? 1f : 1f - CuerpoPlaga.Suave((ciclo - 0.7f) / 0.3f);
                float rema = Mathf.Sin(t * 12f) * sube;
                CuerpoPlaga.Girar(q.Cadera, -48f * sube);
                CuerpoPlaga.Girar(q.Patas[2].Cadera, 48f * sube);
                CuerpoPlaga.Girar(q.Patas[3].Cadera, 48f * sube);
                for (int i = 0; i < 2; i++)
                {
                    float lado = i == 0 ? -1f : 1f;
                    CuerpoPlaga.Girar(q.Patas[i].Cadera, -22f * sube + lado * 30f * rema, 0f, lado * 26f * sube);
                    CuerpoPlaga.Girar(q.Patas[i].Rodilla, 30f * sube);
                }
                CuerpoPlaga.Girar(q.Cabeza, 30f * sube + 6f * Mathf.Sin(t * 19f), 34f * Mathf.Sin(t * 5f) * sube);
            };
            return c;
        }

        // 52: campana de sarro por faldon y un cono de geiser a la espalda que sobrepasa la cabeza.
        static CuerpoPlaga Geiser(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Palido, Piedra, 1.35f);
            c.Estilo = EstiloDeGolpe.Pisoton; c.BrazosAlFrente = false;
            float H = c.Alto, g = c.Grosor;
            var sarro = c.Piel;
            var costra = c.Color_("humo", new Color(0.55f, 0.55f, 0.57f), 0.05f);
            c.Pieza(c.Cadera, CuerpoPlaga.Cono(H * 0.3f, H * 0.14f, H * 0.3f, 14), costra, new Vector3(0f, -H * 0.11f, 0f));
            for (int i = 0; i < 10; i++)
            {
                var q = Quaternion.Euler(0f, i * 36f, 0f);
                c.Pieza(c.Cadera, CuerpoPlaga.Cono(0.004f, H * 0.035f, H * (i % 2 == 0 ? 0.11f : 0.07f), 5), sarro, q * new Vector3(0f, -H * 0.28f, H * 0.27f));
            }
            var cono = c.Hueso(c.Pecho, "Chimenea", new Vector3(0f, c.LargoTorso * 0.1f, -g * 1.6f), new Vector3(-14f, 0f, 0f));
            float y = 0f;
            float[] radios = { 0.23f, 0.18f, 0.14f, 0.11f };
            for (int i = 0; i < 3; i++)
            {
                float alto = H * 0.17f;
                c.Pieza(cono, CuerpoPlaga.Cono(H * radios[i], H * radios[i + 1], alto, 12), i % 2 == 0 ? costra : sarro, new Vector3(0f, y + alto * 0.5f, 0f));
                c.Pieza(cono, CuerpoPlaga.Aro(H * radios[i + 1] * 1.08f, H * 0.025f), sarro, new Vector3(0f, y + alto, 0f));
                y += alto;
            }
            var boca = c.Senal(cono, CuerpoPlaga.Cono(H * 0.085f, H * 0.085f, H * 0.03f, 12), Agua, new Vector3(0f, y + H * 0.005f, 0f));
            var chorro = new Transform[3];
            for (int i = 0; i < 3; i++)
                chorro[i] = c.Senal(cono, CuerpoPlaga.Esfera(H * (0.055f - 0.012f * i)), Agua, new Vector3(H * 0.03f * (i - 1), y + H * (0.07f + 0.08f * i), 0f)).transform;
            for (int i = 0; i < 2; i++)
            {
                float lado = i == 0 ? -1f : 1f;
                c.Pieza(c.Brazos[i].Rodilla, CuerpoPlaga.Cono(g * 0.45f, g * 1.05f, c.LargoBrazo * 0.4f, 8), costra, new Vector3(0f, -c.LargoBrazo * 0.33f, 0f));
                c.Pieza(c.Patas[i].Rodilla, CuerpoPlaga.Cono(g * 1.0f, g * 0.6f, c.LargoPierna * 0.3f, 8), sarro, new Vector3(0f, -c.LargoPierna * 0.32f, 0f));
            }
            c.Extras.Add((b, clip, t, m) =>
            {
                float vivo = clip == Vida.Clips.Morir ? 1f - Mathf.Clamp01(t / CuerpoPlaga.SegundosDeMuerte) : 1f;
                float carga = clip == Vida.Clips.Atacar ? Mathf.Clamp01(t / b.Aviso) : 0f;
                for (int i = 0; i < chorro.Length; i++)
                    chorro[i].localScale = Vector3.one * (vivo * (0.75f + 0.25f * Mathf.Sin(t * (5f + 9f * carga) - i * 1.9f) + 0.9f * carga));
                boca.transform.localScale = Vector3.one * (1f + 0.3f * carga);
            });
            // Se bambolea como olla a presion: el peso pasa de un lado al otro, levanta el pie libre y abre los brazos.
            c.ClipPropioFn = (b, t) =>
            {
                var bb = (CuerpoPlagaBipedo)b;
                float s = Mathf.Sin(t * 2.6f);
                b.Cadera.localPosition += Vector3.right * (0.09f * s);
                CuerpoPlaga.Girar(b.Columna, -6f * Mathf.Abs(s), 0f, -15f * s);
                CuerpoPlaga.Girar(b.Cabeza, -14f * Mathf.Abs(s), 0f, 24f * s);
                for (int i = 0; i < 2; i++)
                {
                    float lado = i == 0 ? -1f : 1f, libre = Mathf.Max(0f, -lado * s);
                    CuerpoPlaga.Girar(bb.Patas[i].Cadera, -44f * libre, 0f, lado * 22f * libre);
                    CuerpoPlaga.Girar(bb.Patas[i].Rodilla, 62f * libre);
                    CuerpoPlaga.Girar(bb.Brazos[i].Cadera, 0f, 0f, lado * (36f + 52f * libre));
                    CuerpoPlaga.Girar(bb.Brazos[i].Rodilla, -30f * libre);
                }
            };
            return c;
        }

        // 53: aguatero de trampas: sombrero de ala ancha, pertiga sobre los hombros y dos cepos abiertos colgando de cadenas.
        static CuerpoPlaga Trampero(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Musgo, Barro, 0.95f);
            c.Estilo = EstiloDeGolpe.Lanzar; c.BrazosAlFrente = false; c.Renguera = 0.35f;
            float H = c.Alto, g = c.Grosor, r = c.RadioCabeza;
            var hierro = c.Color_("plomo", new Color(0.24f, 0.26f, 0.28f), 0.55f);
            var oxido = Herrumbre(c);
            c.Pieza(c.Cabeza, CuerpoPlaga.Cono(r * 2.3f, r * 2.1f, r * 0.18f, 14), oxido, new Vector3(0f, r * 1.45f, -r * 0.1f), new Vector3(-10f, 0f, 0f));
            c.Pieza(c.Cabeza, CuerpoPlaga.Cono(r * 1.05f, r * 0.7f, r * 1.1f, 10), oxido, new Vector3(0f, r * 2.05f, -r * 0.2f), new Vector3(-10f, 0f, 0f));
            float medio = H * 0.55f;
            var yugo = c.Hueso(c.Pecho, "Yugo", new Vector3(0f, c.LargoTorso * 0.55f, -g * 1.1f));
            c.Pieza(yugo, CuerpoPlaga.Cono(g * 0.24f, g * 0.24f, medio * 2f, 8), c.Ropa, Vector3.zero, new Vector3(0f, 0f, 90f));
            var cepos = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                float lado = i == 0 ? -1f : 1f;
                var colgante = cepos[i] = c.Hueso(yugo, "Cadena" + i, new Vector3(lado * medio * 0.94f, 0f, 0f));
                for (int k = 0; k < 5; k++)
                    c.Pieza(colgante, CuerpoPlaga.Aro(g * 0.3f, g * 0.1f), hierro, new Vector3(0f, -H * 0.055f * (k + 0.6f), 0f), new Vector3(90f, k % 2 == 0 ? 0f : 90f, 0f));
                // Cepo abierto de cara al frente: dos quijadas en arco con dientes.
                var centro = new Vector3(0f, -H * 0.44f, 0f);
                float R = H * 0.17f;
                for (int q = 0; q < 2; q++)
                {
                    float signo = q == 0 ? -1f : 1f;
                    for (int k = 0; k <= 6; k++)
                    {
                        float a = (-78f + 26f * k) * Mathf.Deg2Rad;
                        var radial = new Vector3(Mathf.Sin(a), signo * Mathf.Cos(a), 0f);
                        c.Pieza(colgante, CuerpoPlaga.Caja(R * 0.5f, R * 0.14f, R * 0.16f), hierro, centro + radial * R, new Vector3(0f, 0f, Mathf.Atan2(radial.y, radial.x) * Mathf.Rad2Deg + 90f));
                        c.Pieza(colgante, CuerpoPlaga.Cono(R * 0.1f, 0.004f, R * 0.4f, 4), c.Hueso_, centro + radial * (R * 0.75f), Hacia(-radial));
                    }
                }
                c.Senal(colgante, CuerpoPlaga.Cono(R * 0.34f, R * 0.34f, R * 0.1f, 10), Ambar, centro, new Vector3(90f, 0f, 0f));
                c.Pieza(colgante, CuerpoPlaga.Caja(R * 2.2f, R * 0.14f, R * 0.14f), oxido, centro);
            }
            c.Extras.Add((b, clip, t, m) =>
            {
                float vivo = clip == Vida.Clips.Morir ? 1f - Mathf.Clamp01(t / CuerpoPlaga.SegundosDeMuerte) : 1f;
                float amp = clip == Vida.Clips.Caminar || clip == Vida.Clips.Correr ? 20f : 6f;
                for (int i = 0; i < 2; i++) CuerpoPlaga.Girar(cepos[i], amp * vivo * Mathf.Sin(t * 4.2f + i * 2.4f), 0f, 0.4f * amp * vivo * Mathf.Cos(t * 3.1f + i));
                if (clip == Vida.Clips.Atacar) CuerpoPlaga.Girar(yugo, 0f, 40f * Mathf.Clamp01(t / b.Aviso) - 70f * Mathf.Clamp01((t - b.Aviso) / CuerpoPlaga.SegundosDeGolpe), 0f);
            });
            // Tantea el piso con la pierna derecha, dibujando circulos, mientras una mano sujeta la pertiga y la otra cuenta.
            c.ClipPropioFn = (b, t) =>
            {
                var bb = (CuerpoPlagaBipedo)b;
                float a = t * 5.2f, s = Mathf.Sin(a), k = Mathf.Cos(a);
                CuerpoPlaga.Girar(bb.Patas[1].Cadera, -38f + 20f * s, 0f, 24f + 22f * k);
                CuerpoPlaga.Girar(bb.Patas[1].Rodilla, 22f - 16f * s);
                CuerpoPlaga.Girar(b.Columna, 12f + 5f * k, 8f * s, -9f);
                CuerpoPlaga.Girar(b.Cabeza, 30f + 6f * s, 16f * k);
                CuerpoPlaga.Girar(bb.Brazos[0].Cadera, -20f, 0f, -72f);
                CuerpoPlaga.Girar(bb.Brazos[0].Rodilla, -95f);
                CuerpoPlaga.Girar(bb.Brazos[1].Cadera, -55f + 12f * Mathf.Sin(t * 10.4f), 0f, -10f);
                CuerpoPlaga.Girar(bb.Brazos[1].Rodilla, -45f + 20f * Mathf.Cos(t * 10.4f));
            };
            return c;
        }

        // 54: oruga de espinas largas con un canon de cana por hocico.
        static CuerpoPlaga Espinero(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaCadena.Armar(f, padre, Musgo, Monte);
            float g = c.Grosor, r = c.RadioCabeza, H = c.Alto;
            // Racimos de espinas en abanico, cada dos eslabones: la silueta es un erizo estirado.
            for (int i = 1; i < CuerpoPlagaCadena.Eslabones; i += 2)
            {
                float largo = H * (0.52f - 0.035f * i);
                for (int k = -2; k <= 2; k++)
                {
                    var dir = new Vector3(Mathf.Sin(k * 36f * Mathf.Deg2Rad), Mathf.Cos(k * 36f * Mathf.Deg2Rad), -0.45f).normalized;
                    float l = largo * (k % 2 == 0 ? 1f : 0.7f);
                    c.Pieza(c.Cuerpo[i], CuerpoPlaga.Cono(g * 0.14f, 0.004f, l, 5), c.Hueso_, new Vector3(0f, 0f, -c.Paso_ * 0.5f) + dir * (l * 0.5f), Hacia(dir));
                }
            }
            float largoCanon = H * 0.7f;
            c.Pieza(c.Cabeza, CuerpoPlaga.Cono(r * 0.6f, r * 0.38f, largoCanon, 8), c.Hueso_, new Vector3(0f, r * 0.15f, r * 0.6f + largoCanon * 0.5f), new Vector3(90f, 0f, 0f));
            for (int i = 0; i < 4; i++)
                c.Pieza(c.Cabeza, CuerpoPlaga.Aro(r * (0.64f - 0.06f * i), r * 0.16f), c.Ropa, new Vector3(0f, r * 0.15f, r * 0.9f + largoCanon * 0.27f * i), new Vector3(90f, 0f, 0f));
            var mira = c.Senal(c.Cabeza, CuerpoPlaga.Esfera(r * 0.36f), Sangre, new Vector3(0f, r * 1.1f, r * 0.5f)).transform;
            var dardo = c.Senal(c.Cabeza, CuerpoPlaga.Cono(r * 0.24f, 0.004f, r * 1.1f, 5), Sangre, new Vector3(0f, r * 0.15f, r * 0.6f + largoCanon + r * 0.3f), new Vector3(90f, 0f, 0f)).transform;
            for (int i = 0; i < 3; i++)
                c.Pieza(c.Cabeza, CuerpoPlaga.Cono(r * 0.25f, 0.004f, r * 2f, 4), c.Ropa, new Vector3((i - 1) * r * 0.8f, r * 1.2f, -r * 0.7f), new Vector3(-55f, 0f, (1 - i) * 30f));
            c.Extras.Add((b, clip, t, m) =>
            {
                float carga = clip == Vida.Clips.Atacar ? Mathf.Clamp01(t / b.Aviso) : 0f;
                mira.localScale = Vector3.one * (1f + 0.6f * carga);
                dardo.localScale = Vector3.one * (clip == Vida.Clips.Atacar && t > b.Aviso ? 0.05f : 1f);
                if (clip != Vida.Clips.Atacar) return;
                // Se planta a apuntar: compensa el cabeceo de la base para dejar el canon nivelado.
                var q = (CuerpoPlagaCadena)b;
                CuerpoPlaga.Girar(q.Cabeza, 20f * carga, 0f);
            });
            // Se alza de golpe, sostiene la punteria barriendo en pasos secos, y se deja caer.
            c.ClipPropioFn = (b, t) =>
            {
                var q = (CuerpoPlagaCadena)b;
                float ciclo = Mathf.Repeat(t / 2.4f, 1f);
                float alza = ciclo < 0.15f ? CuerpoPlaga.Suave(ciclo / 0.15f) : ciclo < 0.75f ? 1f : 1f - CuerpoPlaga.Suave((ciclo - 0.75f) / 0.25f);
                float paso = Mathf.Floor(ciclo * 6f) % 3f - 1f;
                q.Cadera.localPosition += Vector3.up * (q.Paso_ * 2.4f * alza);
                CuerpoPlaga.Girar(q.Cuerpo[0], -48f * alza);
                CuerpoPlaga.Girar(q.Cuerpo[3], 48f * alza);
                CuerpoPlaga.Girar(q.Cuello, 0f, 30f * paso * alza);
                CuerpoPlaga.Girar(q.Cabeza, 44f * alza + 5f * Mathf.Sin(t * 24f) * alza);
                CuerpoPlaga.Girar(q.Mandibula, 30f * alza);
            };
            return c;
        }

        // 55: flaquisimo y doblado, capucha en punta, jirones y dos hoces de acero mas largas que los antebrazos.
        static CuerpoPlaga Acechador(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piedra, Noche, 0.62f);
            c.Estilo = EstiloDeGolpe.Zarpazo; c.BrazosAlFrente = false;
            float H = c.Alto, g = c.Grosor, r = c.RadioCabeza;
            var acero = c.Color_("cromo", new Color(0.75f, 0.76f, 0.8f), 0.85f);
            c.Pieza(c.Cabeza, CuerpoPlaga.Cono(r * 1.45f, 0.01f, r * 3.4f, 8), c.Ropa, new Vector3(0f, r * 1.9f, -r * 0.9f), new Vector3(-40f, 0f, 0f));
            for (int i = 0; i < 2; i++)
            {
                float lado = i == 0 ? -1f : 1f;
                c.Senal(c.Cabeza, CuerpoPlaga.Esfera(r * 0.24f), Sangre, new Vector3(lado * r * 0.4f, r * 0.9f, r * 0.95f));
                // Hoz: tres tramos que se curvan hacia adelante desde la muneca.
                var p = new Vector3(lado * g * 0.3f, -g * 0.6f, 0f);
                for (int k = 0; k < 4; k++)
                {
                    var dir = Quaternion.Euler(-24f * k, 0f, 0f) * new Vector3(lado * 0.12f, -1f, 0.05f).normalized;
                    float largo = H * 0.09f;
                    c.Pieza(c.Brazos[i].Pie, CuerpoPlaga.Cono(g * (0.55f - 0.12f * k), g * (0.43f - 0.12f * k) + 0.004f, largo, 4), acero, p + dir * (largo * 0.5f), Hacia(dir), new Vector3(0.45f, 1f, 1.5f));
                    p += dir * (largo * 0.92f);
                }
                c.Pieza(c.Brazos[i].Rodilla, CuerpoPlaga.Cono(g * 0.45f, 0.004f, H * 0.2f, 4), acero, new Vector3(0f, H * 0.03f, -g * 0.9f), Hacia(new Vector3(0f, 1f, -0.7f)));
            }
            var jirones = new Transform[5];
            for (int i = 0; i < jirones.Length; i++)
            {
                float x = (i - 2) * g * 0.9f, largo = H * (i % 2 == 0 ? 0.42f : 0.3f);
                jirones[i] = c.Hueso(c.Pecho, "Jiron" + i, new Vector3(x, c.LargoTorso * 0.38f, -g * 1.1f), new Vector3(34f, 0f, (i - 2) * 9f));
                c.Pieza(jirones[i], CuerpoPlaga.Caja(g * 0.85f, largo, 0.015f), i % 2 == 0 ? c.Ropa : Hollin(c), new Vector3(0f, -largo * 0.5f, 0f));
                c.Pieza(jirones[i], CuerpoPlaga.Cono(g * 0.42f, 0.004f, H * 0.09f, 4), c.Ropa, new Vector3(0f, -largo - H * 0.045f, 0f), new Vector3(180f, 0f, 0f), new Vector3(1f, 1f, 0.1f));
            }
            c.Extras.Add((b, clip, t, m) =>
            {
                float vivo = clip == Vida.Clips.Morir ? 1f - Mathf.Clamp01(t / CuerpoPlaga.SegundosDeMuerte) : 1f;
                float vuelo = clip == Vida.Clips.Correr ? 38f : clip == Vida.Clips.Caminar ? 16f : 0f;
                for (int i = 0; i < jirones.Length; i++) CuerpoPlaga.Girar(jirones[i], (vuelo + 8f * Mathf.Sin(t * 6f + i * 1.3f)) * vivo);
            });
            // Afila una hoz contra la otra en tajos cortos y gira la cabeza a saltos, escuchando.
            c.ClipPropioFn = (b, t) =>
            {
                var bb = (CuerpoPlagaBipedo)b;
                float tajo = Mathf.Sin(t * 8.5f);
                float giro = Mathf.Floor(Mathf.Repeat(t * 1.7f, 4f));
                float mira = giro < 1f ? 0f : giro < 2f ? 55f : giro < 3f ? 0f : -55f;
                CuerpoPlaga.Girar(b.Columna, 6f, 16f * Mathf.Sin(t * 1.9f));
                CuerpoPlaga.Girar(b.Cabeza, -18f, mira, mira * 0.35f);
                for (int i = 0; i < 2; i++)
                {
                    float lado = i == 0 ? -1f : 1f;
                    CuerpoPlaga.Girar(bb.Brazos[i].Cadera, -58f + lado * 22f * tajo, -lado * 30f, -lado * (14f + 10f * tajo));
                    CuerpoPlaga.Girar(bb.Brazos[i].Rodilla, -62f - lado * 30f * tajo);
                }
            };
            return c;
        }
    }
}
