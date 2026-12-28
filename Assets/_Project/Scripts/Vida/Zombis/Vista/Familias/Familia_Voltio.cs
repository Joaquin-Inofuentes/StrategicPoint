using UnityEngine;

namespace SP.Vida.Plaga
{
    // Frio y electricidad: piel azulada y trapos azul noche. Lo helado se ve en cristales, lo electrico en cobre y bobinas.
    public static class VistaVoltio
    {
        static readonly Color Piel = new Color(0.52f, 0.62f, 0.70f), Ropa = new Color(0.11f, 0.15f, 0.27f);
        static readonly Color Escarcha = new Color(0.60f, 0.95f, 1f), Chispa = new Color(0.45f, 0.62f, 1f);

        public static CuerpoPlaga Armar(FichaZombi f, Transform padre)
        {
            switch (f.Ataque)
            {
                case 22: return Escarchador(f, padre);
                case 23: return Voltaico(f, padre);
                case 24: return Pulso(f, padre);
                case 25: return Estatico(f, padre);
                default: return Gelido(f, padre);
            }
        }

        static Material Hielo(CuerpoPlaga c) => c.Color_("hielo", new Color(0.72f, 0.88f, 0.98f), 0.9f);
        static Material Cobre(CuerpoPlaga c) => c.Color_("cobre", new Color(0.72f, 0.42f, 0.18f), 0.7f);

        // Gelido: una bocina de hielo por boca (de ahi sale el cono) y dos penachos de cristales en la espalda.
        static CuerpoPlaga Gelido(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 0.8f);
            c.Estilo = EstiloDeGolpe.Escupir; c.BrazosAlFrente = false;
            var hielo = Hielo(c);
            float r = c.RadioCabeza, g = c.Grosor, alto = c.Alto;
            var bocina = c.Hueso(c.Cabeza, "Bocina", new Vector3(0f, r * 0.4f, r * 0.8f), new Vector3(90f, 0f, 0f));
            c.Pieza(bocina, CuerpoPlaga.Cono(r * 0.45f, r * 1.75f, r * 2.6f, 10), hielo, new Vector3(0f, r * 1.3f, 0f));
            c.Pieza(bocina, CuerpoPlaga.Aro(r * 1.75f, r * 0.3f), hielo, new Vector3(0f, r * 2.6f, 0f));
            for (int i = 0; i < 9; i++)
            {
                var q = Quaternion.Euler(0f, i * 40f, 0f);
                c.Pieza(bocina, CuerpoPlaga.Cono(r * 0.22f, 0.004f, r * (i % 2 == 0 ? 1.3f : 0.8f), 5), hielo, q * new Vector3(0f, r * 3f, r * 1.7f), new Vector3(14f, i * 40f, 0f));
            }
            c.Senal(bocina, CuerpoPlaga.Esfera(r * 0.75f), Escarcha, new Vector3(0f, r * 2.45f, 0f));
            for (int lado = -1; lado <= 1; lado += 2)
                for (int i = 0; i < 4; i++)
                {
                    float largo = alto * (0.34f - 0.055f * i), abre = lado * (18f + 17f * i), atras = -18f - 9f * i;
                    var rot = Quaternion.Euler(atras, 0f, -abre);
                    var base_ = new Vector3(lado * c.AnchoHombros * 0.3f, c.LargoTorso * (0.42f - 0.06f * i), -g * 0.8f);
                    c.Pieza(c.Pecho, CuerpoPlaga.Cono(g * (0.85f - 0.12f * i), 0.006f, largo, 5), hielo, base_ + rot * new Vector3(0f, largo * 0.5f, 0f), rot.eulerAngles);
                }
            foreach (var brazo in c.Brazos)
                for (int i = 0; i < 3; i++)
                    c.Pieza(brazo.Rodilla, CuerpoPlaga.Cono(0.004f, g * 0.28f, alto * (0.09f - 0.015f * i), 5), hielo, new Vector3(0f, -c.LargoBrazo * (0.12f + 0.13f * i), -g * 0.55f - alto * (0.035f - 0.006f * i)), new Vector3(35f, 0f, 0f));
            c.Extras.Add((b, clip, t, m) =>
            {
                // Mientras sopla (tras el golpe) sostiene la postura: cabeza adelante y brazos abiertos hacia atras.
                if (clip != Vida.Clips.Atacar || t < b.Aviso) return;
                float k = Mathf.Clamp01((t - b.Aviso) / 0.2f) * Mathf.Clamp01((b.Aviso + 2.4f - t) / 0.3f);
                if (k <= 0f) return;
                float tiembla = Mathf.Sin(t * 37f);
                CuerpoPlaga.Girar(b.Columna, 16f * k); CuerpoPlaga.Girar(b.Cabeza, -8f * k, 5f * tiembla * k);
                for (int i = 0; i < 2; i++) CuerpoPlaga.Girar(c.Brazos[i].Cadera, 38f * k, 0f, (i == 0 ? -1f : 1f) * 28f * k);
                bocina.localScale = Vector3.one * (1f + (0.18f + 0.05f * tiembla) * k);
            });
            c.ClipPropioFn = (b, t) =>
            {
                // Tirita abrazado frotandose los brazos y cada tanto resopla hacia arriba.
                float resopla = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(t * 2.7f)), 3f);
                CuerpoPlaga.Girar(b.Columna, 12f - 26f * resopla);
                CuerpoPlaga.Girar(b.Cabeza, 18f - 58f * resopla, 4f * Mathf.Sin(t * 31f));
                for (int i = 0; i < 2; i++)
                {
                    float lado = i == 0 ? -1f : 1f, frota = Mathf.Sin(t * 9.5f + i * Mathf.PI);
                    CuerpoPlaga.Girar(c.Brazos[i].Cadera, -52f + 24f * frota, 0f, -lado * (22f + 10f * frota));
                    CuerpoPlaga.Girar(c.Brazos[i].Rodilla, -92f - 20f * frota, 0f, -lado * 38f);
                }
            };
            return c;
        }

        // Escarcha: babosa con una vela de placas de hielo en el lomo, aletas planas a los costados y un copo en la frente.
        static CuerpoPlaga Escarchador(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaCadena.Armar(f, padre, Piel, Ropa);
            var hielo = Hielo(c);
            float g = c.Grosor, r = c.RadioCabeza;
            for (int i = 1; i < 8; i++)
            {
                float alto = g * (2.7f - Mathf.Abs(i - 3) * 0.42f);
                c.Pieza(c.Cuerpo[i], CuerpoPlaga.Cono(c.Paso_ * 0.62f, c.Paso_ * 0.12f, alto, 6), hielo, new Vector3(0f, g * 0.3f + alto * 0.45f, -c.Paso_ * 0.6f), new Vector3(-16f, 0f, 0f), new Vector3(0.22f, 1f, 1f));
                c.Senal(c.Cuerpo[i], CuerpoPlaga.Esfera(g * 0.13f), Escarcha, new Vector3(0f, g * 0.3f + alto * 0.95f, -c.Paso_ * 0.6f - alto * 0.14f));
            }
            for (int lado = -1; lado <= 1; lado += 2)
            {
                foreach (int i in new[] { 1, 4, 7 })
                {
                    float ancho = g * (i == 1 ? 1.9f : i == 4 ? 1.4f : 0.9f);
                    c.Pieza(c.Cuerpo[i], CuerpoPlaga.Cono(ancho * 0.45f, 0.008f, ancho, 4), hielo, new Vector3(lado * (g * 0.35f + ancho * 0.45f), -g * 0.22f, -c.Paso_ * 0.5f), new Vector3(0f, lado * 25f, -lado * 90f), new Vector3(0.18f, 1f, 1f));
                }
                for (int i = 0; i < 3; i++)
                    c.Pieza(c.Mandibula, CuerpoPlaga.Cono(r * 0.2f, 0.004f, r * 1.1f, 5), hielo, new Vector3(lado * r * (0.3f + 0.4f * i), -r * 0.05f, r * (1.9f - 0.3f * i)), new Vector3(90f, lado * 14f * i, 0f));
            }
            c.Pieza(c.Mandibula, CuerpoPlaga.Caja(r * 2.8f, r * 0.22f, r * 1.3f), hielo, new Vector3(0f, -r * 0.3f, r * 0.9f));
            var copo = c.Hueso(c.Cabeza, "Copo", new Vector3(0f, r * 1.5f, r * 0.2f));
            for (int i = 0; i < 6; i++)
            {
                var q = Quaternion.Euler(0f, 0f, i * 60f);
                c.Pieza(copo, CuerpoPlaga.Caja(r * 0.22f, r * 1.7f, r * 0.14f), hielo, q * new Vector3(0f, r * 0.85f, 0f), new Vector3(0f, 0f, i * 60f));
                c.Pieza(copo, CuerpoPlaga.Caja(r * 0.75f, r * 0.14f, r * 0.12f), hielo, q * new Vector3(0f, r * 1.25f, 0f), new Vector3(0f, 0f, i * 60f));
            }
            c.Senal(copo, CuerpoPlaga.Esfera(r * 0.35f), Escarcha, Vector3.zero);
            c.Extras.Add((b, clip, t, m) => { CuerpoPlaga.Girar(copo, 0f, 0f, clip == Vida.Clips.Morir ? 0f : clip == Vida.Clips.Atacar ? t * t * 220f : t * 35f); });
            c.ClipPropioFn = (b, t) =>
            {
                // Se enrosca en C hacia un lado y hacia el otro mientras alza la cabeza: deja la pista de hielo.
                float rosca = Mathf.Sin(t * 2.3f), alza = Mathf.Max(0f, Mathf.Sin(t * 4.6f));
                for (int i = 1; i < CuerpoPlagaCadena.Eslabones; i++) CuerpoPlaga.Girar(c.Cuerpo[i], 0f, 24f * rosca);
                c.Cadera.localPosition += Vector3.up * (c.Paso_ * 1.95f * alza);
                CuerpoPlaga.Girar(c.Cuerpo[0], -34f * alza, -40f * rosca); CuerpoPlaga.Girar(c.Cuerpo[3], 34f * alza);
                CuerpoPlaga.Girar(c.Cabeza, 40f * alza - 8f * Mathf.Abs(rosca), -30f * rosca, 8f * rosca); CuerpoPlaga.Girar(c.Mandibula, 30f * alza);
            };
            return c;
        }

        // Voltaico: altisimo, dos mastiles de bobina que le salen de los hombros y electrodos en las manos.
        static CuerpoPlaga Voltaico(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 0.7f);
            c.Estilo = EstiloDeGolpe.Canalizar; c.BrazosAlFrente = false;
            var cobre = Cobre(c);
            float g = c.Grosor, alto = c.Alto, largo = alto * 0.46f;
            for (int lado = -1; lado <= 1; lado += 2)
            {
                var mastil = c.Hueso(c.Pecho, lado < 0 ? "MastilI" : "MastilD", new Vector3(lado * c.AnchoHombros * 0.4f, c.LargoTorso * 0.45f, -g * 0.7f), new Vector3(-6f, 0f, -lado * 24f));
                c.Pieza(mastil, CuerpoPlaga.Cono(g * 0.3f, g * 0.2f, largo, 6), c.Oscuro, new Vector3(0f, largo * 0.5f, 0f));
                for (int i = 0; i < 5; i++)
                    c.Pieza(mastil, CuerpoPlaga.Aro(g * (0.85f - 0.09f * i), g * 0.2f), cobre, new Vector3(0f, largo * (0.22f + 0.13f * i), 0f));
                c.Senal(mastil, CuerpoPlaga.Esfera(g * 1.05f), Chispa, new Vector3(0f, largo + g * 0.6f, 0f));
                c.Extras.Add((b, clip, t, m) => { if (clip == Vida.Clips.Atacar) mastil.localScale = new Vector3(1f, 1f + 0.18f * Mathf.Clamp01(t / b.Aviso), 1f); });
            }
            for (int i = 0; i < 3; i++)
                c.Pieza(c.Columna, CuerpoPlaga.Aro(g * (1.45f + 0.1f * i), g * 0.22f), cobre, new Vector3(0f, c.LargoTorso * (0.1f + 0.2f * i), 0f));
            foreach (var brazo in c.Brazos)
            {
                c.Pieza(brazo.Pie, CuerpoPlaga.Esfera(g * 0.75f), cobre, new Vector3(0f, -g * 0.5f, 0f));
                for (int i = -1; i <= 1; i++)
                    c.Senal(brazo.Pie, CuerpoPlaga.Cono(g * 0.18f, 0.004f, alto * 0.11f, 5), Chispa, new Vector3(i * g * 0.6f, -g * 0.8f - alto * 0.05f, 0f), new Vector3(180f, 0f, i * 28f));
            }
            c.ClipPropioFn = (b, t) =>
            {
                // Se pasa la chispa de un brazo al otro: uno sube mientras el otro baja, con latigazos de cabeza.
                for (int i = 0; i < 2; i++)
                {
                    float lado = i == 0 ? -1f : 1f, s = Mathf.Sin(t * 6.4f + i * Mathf.PI);
                    CuerpoPlaga.Girar(c.Brazos[i].Cadera, 0f, 0f, lado * (92f + 68f * s));
                    CuerpoPlaga.Girar(c.Brazos[i].Rodilla, -20f, 0f, lado * (35f + 45f * Mathf.Sin(t * 6.4f + i * Mathf.PI + 1.4f)));
                }
                CuerpoPlaga.Girar(b.Columna, 0f, 0f, 9f * Mathf.Sin(t * 6.4f));
                CuerpoPlaga.Girar(b.Cabeza, -10f, 0f, 30f * Mathf.Sign(Mathf.Sin(t * 3.2f)) * Mathf.Abs(Mathf.Sin(t * 12.8f)));
            };
            return c;
        }

        // Pulso: rechoncho dentro de un aro emisor mas ancho que el; el aro gira y se infla antes de la onda.
        static CuerpoPlaga Pulso(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 1.35f);
            c.Estilo = EstiloDeGolpe.Estallar; c.BrazosAlFrente = false;
            var cobre = Cobre(c);
            float g = c.Grosor, radio = c.Alto * 0.45f;
            var aro = c.Hueso(c.Pecho, "Aro", new Vector3(0f, c.LargoTorso * 0.25f, -g * 1.5f));
            c.Pieza(aro, CuerpoPlaga.Aro(radio, g * 0.6f), c.Oscuro, Vector3.zero, new Vector3(90f, 0f, 0f));
            c.Pieza(aro, CuerpoPlaga.Aro(radio * 0.7f, g * 0.25f), cobre, Vector3.zero, new Vector3(90f, 0f, 0f));
            for (int i = 0; i < 6; i++)
            {
                var q = Quaternion.Euler(0f, 0f, i * 60f);
                c.Pieza(aro, CuerpoPlaga.Caja(g * 0.22f, radio, g * 0.22f), cobre, q * new Vector3(0f, radio * 0.5f, 0f), new Vector3(0f, 0f, i * 60f));
                c.Pieza(aro, CuerpoPlaga.Caja(g * 0.9f, g * 0.9f, g * 0.9f), c.Oscuro, q * new Vector3(0f, radio, 0f), new Vector3(0f, 0f, i * 60f));
                c.Senal(aro, CuerpoPlaga.Esfera(g * 0.42f), Chispa, q * new Vector3(0f, radio + g * 0.65f, 0f));
            }
            var nucleo = c.Senal(c.Pecho, CuerpoPlaga.Esfera(g * 0.8f), Chispa, new Vector3(0f, c.LargoTorso * 0.12f, g * 0.95f));
            c.Pieza(c.Pecho, CuerpoPlaga.Aro(g * 0.95f, g * 0.2f), cobre, new Vector3(0f, c.LargoTorso * 0.12f, g * 1.1f), new Vector3(90f, 0f, 0f));
            c.Extras.Add((b, clip, t, m) =>
            {
                if (clip == Vida.Clips.Atacar)
                {
                    float carga = Mathf.Clamp01(t / b.Aviso), suelta = Mathf.Clamp01((t - b.Aviso) / CuerpoPlaga.SegundosDeGolpe);
                    float vuelta = Mathf.Clamp01((t - b.Aviso - CuerpoPlaga.SegundosDeGolpe) / CuerpoPlaga.SegundosDeRecuperacion);
                    CuerpoPlaga.Girar(aro, 0f, 0f, 420f * carga * carga);
                    aro.localScale = Vector3.one * (1f - 0.18f * carga * (1f - suelta) + 0.45f * suelta * (1f - vuelta));
                }
                else if (clip != Vida.Clips.Morir) CuerpoPlaga.Girar(aro, 0f, 0f, t * 25f + m * 40f);
            });
            c.ClipPropioFn = (b, t) =>
            {
                // Late: los dos brazos a la vez suben en arco hasta arriba y bajan; el pecho da un golpe doble como un corazon.
                float ciclo = Mathf.Repeat(t / 1.6f, 1f);
                float latido = Mathf.Max(0f, Mathf.Sin(ciclo * Mathf.PI * 8f)) * (ciclo < 0.5f ? 1f : 0f);
                float arco = 0.5f - 0.5f * Mathf.Cos(ciclo * Mathf.PI * 2f);
                for (int i = 0; i < 2; i++)
                {
                    float lado = i == 0 ? -1f : 1f;
                    CuerpoPlaga.Girar(c.Brazos[i].Cadera, 0f, 0f, lado * 165f * arco);
                    CuerpoPlaga.Girar(c.Brazos[i].Rodilla, -30f * latido, 0f, -lado * 50f * arco);
                }
                CuerpoPlaga.Girar(b.Columna, 24f * latido); CuerpoPlaga.Girar(b.Cabeza, -30f * arco + 20f * latido);
                nucleo.transform.localScale = Vector3.one * (1f + 0.5f * latido);
            };
            return c;
        }

        // Estatico: cuadrupedo con un abanico de varillas de cobre en el lomo y una bola erizada en la cola. Las chispas crecen al caminar.
        static CuerpoPlaga Estatico(FichaZombi f, Transform padre)
        {
            var c = CuerpoPlagaCuadrupedo.Armar(f, padre, Piel, Ropa, 1.1f);
            var cobre = Cobre(c);
            float g = c.Grosor, alto = c.Alto, lomo = c.Lomo;
            var chispas = new Transform[10];
            int n = 0;
            for (int fila = 0; fila < 5; fila++)
            {
                bool delante = fila > 2;
                Transform hueso = delante ? c.Pecho : c.Columna;
                float z = delante ? lomo * (0.04f + 0.2f * (fila - 3)) : lomo * (0.03f + 0.22f * fila);
                for (int i = -2; i <= 2; i++)
                {
                    float largo = alto * (0.52f - 0.07f * Mathf.Abs(i) - 0.05f * Mathf.Abs(fila - 2));
                    var rot = Quaternion.Euler(-24f + fila * 3f, 0f, -i * 27f);
                    var pie = new Vector3(i * c.Ancho * 0.2f, g * 0.9f, z);
                    c.Pieza(hueso, CuerpoPlaga.Cono(g * 0.2f, 0.008f, largo, 5), cobre, pie + rot * new Vector3(0f, largo * 0.5f, 0f), rot.eulerAngles);
                    if (i != 0 && Mathf.Abs(i) != 2) continue;
                    var punta = c.Senal(hueso, CuerpoPlaga.Esfera(g * 0.17f), Chispa, pie + rot * new Vector3(0f, largo, 0f));
                    if (i != 0 && n < chispas.Length) chispas[n++] = punta.transform;
                }
            }
            var bola = c.Cola[2];
            float cola = f.Proporciones[5] * alto / 3f;
            c.Senal(bola, CuerpoPlaga.Esfera(g * 0.9f), Chispa, new Vector3(0f, 0f, -cola - g * 0.5f));
            for (int i = 0; i < 8; i++)
            {
                var rot = Quaternion.Euler(i * 45f, 0f, i % 2 == 0 ? 35f : -35f);
                c.Pieza(bola, CuerpoPlaga.Cono(g * 0.22f, 0.006f, g * 1.6f, 5), cobre, new Vector3(0f, 0f, -cola - g * 0.5f) + rot * new Vector3(0f, g * 1.3f, 0f), rot.eulerAngles);
            }
            for (int lado = -1; lado <= 1; lado += 2)
                c.Pieza(c.Cabeza, CuerpoPlaga.Cono(c.RadioCabeza * 0.28f, 0.006f, c.RadioCabeza * 2.6f, 6), cobre, new Vector3(lado * c.RadioCabeza * 1.1f, c.RadioCabeza * 0.7f, c.RadioCabeza * 1.3f), new Vector3(62f, lado * 24f, 0f));
            c.Extras.Add((b, clip, t, m) =>
            {
                float carga = clip == Vida.Clips.Caminar || clip == Vida.Clips.Correr ? Mathf.Clamp01(m / 14f) : clip == Vida.Clips.Atacar ? Mathf.Clamp01(t / b.Aviso) : 0f;
                for (int i = 0; i < chispas.Length; i++)
                    if (chispas[i] != null) chispas[i].localScale = Vector3.one * (clip == Vida.Clips.Morir ? 0.6f : 1f + carga * (1.2f + 0.8f * Mathf.Sin(t * 29f + i * 2.1f)));
            });
            c.ClipPropioFn = (b, t) =>
            {
                // Se sacude como un perro mojado y despues se rasca con la pata delantera izquierda.
                float ciclo = Mathf.Repeat(t / 2.4f, 1f);
                float sacude = ciclo < 0.5f ? Mathf.Sin(ciclo * 2f * Mathf.PI) : 0f, rasca = ciclo >= 0.5f ? Mathf.Sin((ciclo - 0.5f) * 2f * Mathf.PI) : 0f;
                float s = Mathf.Sin(t * 17f);
                CuerpoPlaga.Girar(b.Columna, 0f, 0f, 20f * s * sacude); CuerpoPlaga.Girar(b.Pecho, 0f, 0f, -26f * s * sacude);
                CuerpoPlaga.Girar(b.Cabeza, 35f * rasca, -35f * rasca, 45f * Mathf.Sin(t * 17f + 1.2f) * sacude);
                CuerpoPlaga.Girar(c.Patas[0].Cadera, -70f * rasca + 25f * rasca * Mathf.Sin(t * 14f)); CuerpoPlaga.Girar(c.Patas[0].Rodilla, 95f * rasca);
                for (int i = 0; i < 3; i++) CuerpoPlaga.Girar(c.Cola[i], 6f * Mathf.Abs(rasca), 30f * Mathf.Sin(t * 17f - i) * sacude);
            };
            return c;
        }
    }
}
