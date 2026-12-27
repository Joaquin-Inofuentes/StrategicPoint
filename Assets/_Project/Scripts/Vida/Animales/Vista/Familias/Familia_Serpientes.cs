using UnityEngine;

namespace SP.Vida.Fauna
{
    // Serpientes (esqueleto Cadena): cada especie tiene piezas propias (capucha, cuernos, cabeza en hoja, hocico en punta...),
    // una postura de reposo (erguida, enroscada, senuelo) y un gesto propio.
    [FamiliaVida("serpientes", FamiliasAnimales.Reptiles)]
    public sealed class FamiliaSerpientes : FamiliaAnimal
    {
        const int N = Cadena.N;

        static float Radio(FichaAnimal f, int i) => f.P(1) * f.Alto * 0.5f * Mathf.Lerp(1f, f.P(2), Mathf.Pow((float)i / N, 1.4f));
        static float Tramo(FichaAnimal f) => f.P(0) * f.Alto / N;
        static float Unidad(FichaAnimal f) => Mathf.Max(Tramo(f) * 2f, f.Alto * 0.3f);

        // ------------------------------------------------------------ piezas
        public override void Construir(CuerpoAnimal c, FichaAnimal f)
        {
            var cabeza = c.Hueso("cabeza");
            float hr = f.P(3) * f.Alto * 0.5f, seg = Tramo(f);
            var s = new Transform[N];
            for (int i = 0; i < N; i++) s[i] = c.Hueso("s" + (i + 1));

            // mancha sobre el lomo del tramo i (k: 0 adelante .. 1 atras)
            void Lomo(int i, int color, float ancho, float largo, float k, float lado = 0f)
            {
                float r = Mathf.Lerp(Radio(f, i), Radio(f, i + 1), k), dr = Radio(f, i + 1) - Radio(f, i);
                c.Elip(s[i], color, new Vector3(r * ancho, r * 0.3f, seg * largo), new Vector3(lado * r * 0.6f, dr * k + r * (lado == 0f ? 0.8f : 0.62f), -seg * k), new Vector3(0f, 0f, -lado * 34f));
            }
            // cabeza de vibora en hoja: placa triangular mas dos carrillos que le dan volumen
            void Hoja(float ancho, float alto, float punta)
            {
                c.Lamina(cabeza, 0, hr * alto, new Vector3(-hr * 0.25f, 0f, punta * hr), new Vector3(hr * 0.25f, 0f, punta * hr), new Vector3(hr * ancho, 0f, hr * 0.2f),
                    new Vector3(hr * ancho * 0.65f, 0f, -hr * 0.45f), new Vector3(-hr * ancho * 0.65f, 0f, -hr * 0.45f), new Vector3(-hr * ancho, 0f, hr * 0.2f));
                for (int lado = -1; lado <= 1; lado += 2)
                    c.Elip(cabeza, 0, new Vector3(hr * ancho * 0.48f, hr * alto * 0.95f, hr * 0.7f), new Vector3(lado * hr * ancho * 0.46f, 0f, hr * 0.15f), new Vector3(0f, -lado * 24f, 0f));
            }

            switch (f.Id)
            {
                case "serpientes-01":   // capucha sobre los tres primeros tramos, con anteojos atras y placas claras adelante
                {
                    float r = Radio(f, 0);
                    float[] w = { 1.2f, 2.9f, 3.7f, 2.7f, 1f };
                    for (int i = 0; i < 4; i++)
                        c.Lamina(s[i], 0, r * 0.55f, new Vector3(-r * w[i], 0f, 0f), new Vector3(r * w[i], 0f, 0f), new Vector3(r * w[i + 1], 0f, -seg), new Vector3(-r * w[i + 1], 0f, -seg));
                    for (int i = 0; i < 3; i++)
                        c.Elip(s[i], 1, new Vector3(r * 1.1f, r * 0.2f, seg * 0.42f), new Vector3(0f, -r * 0.95f, -seg * 0.5f));
                    for (int lado = -1; lado <= 1; lado += 2)
                    {
                        c.Elip(s[1], 1, new Vector3(r * 0.95f, r * 0.2f, seg * 0.38f), new Vector3(lado * r * 1.25f, r * 1.0f, -seg * 0.75f));
                        c.Elip(s[1], 2, new Vector3(r * 0.5f, r * 0.2f, seg * 0.2f), new Vector3(lado * r * 1.25f, r * 1.14f, -seg * 0.75f));
                    }
                    c.Elip(s[1], 1, new Vector3(r * 0.8f, r * 0.15f, seg * 0.08f), new Vector3(0f, r * 1.0f, -seg * 0.6f));
                    break;
                }
                case "serpientes-02":   // cabeza triangular, rombos en el lomo y cola a bandas
                    Hoja(1.35f, 0.32f, 2.0f);
                    for (int i = 0; i < 9; i++)
                    {
                        Lomo(i, 2, 0.75f, 0.42f, 0.5f);
                        Lomo(i, 1, 0.28f, 0.14f, 0.95f);
                    }
                    for (int i = 9; i < N; i++) Lomo(i, i % 2 == 0 ? 1 : 2, 1.05f, 0.3f, 0.5f);
                    for (int i = 0; i < 2; i++)   // juntas claras entre los anillos del cascabel
                    {
                        float r0 = Radio(f, 0), rc = (Radio(f, N) + r0 * (0.35f - (i + 0.5f) * 0.07f)) * 1.25f;
                        var q = new Vector3(0f, Radio(f, N) - Radio(f, N - 1) + r0 * 0.1f, -seg - (i + 0.5f) * r0 * 0.45f);
                        c.Tubo(s[N - 1], 1, q + new Vector3(0f, 0f, r0 * 0.05f), q - new Vector3(0f, 0f, r0 * 0.05f), rc * 0.95f, rc * 0.95f);
                    }
                    for (int lado = -1; lado <= 1; lado += 2)
                        c.Tubo(cabeza, 2, new Vector3(lado * hr * 0.6f, hr * 0.2f, hr * 1.4f), new Vector3(lado * hr * 1.15f, -hr * 0.1f, -hr * 0.1f), hr * 0.14f, hr * 0.2f);
                    break;
                case "serpientes-03":   // cuernos largos sobre los ojos
                    Hoja(1.45f, 0.3f, 1.9f);
                    for (int lado = -1; lado <= 1; lado += 2)
                    {
                        var h = c.Hueso(lado < 0 ? "cuernoI" : "cuernoD", cabeza, new Vector3(lado * hr * 0.65f, hr * 0.4f, hr * 1.1f));
                        var punta = new Vector3(lado * hr * 0.55f, hr * 1.9f, -hr * 0.35f);
                        c.Tubo(h, 2, Vector3.zero, punta, hr * 0.26f, 0f);
                        c.Punta(h, punta);
                    }
                    for (int i = 0; i < N - 1; i++) Lomo(i, 2, 0.4f, 0.25f, 0.5f, i % 2 == 0 ? 1f : -1f);
                    break;
                case "serpientes-04":   // cabeza en hoja enorme, cuernitos de nariz y dibujo de alfombra
                {
                    Hoja(1.75f, 0.34f, 2.2f);
                    for (int lado = -1; lado <= 1; lado += 2)
                    {
                        c.Tubo(cabeza, 2, new Vector3(lado * hr * 0.2f, hr * 0.15f, hr * 1.95f), new Vector3(lado * hr * 0.5f, hr * 1.15f, hr * 2.25f), hr * 0.2f, 0f);
                        c.Tubo(cabeza, 2, new Vector3(lado * hr * 0.7f, hr * 0.25f, hr * 1.1f), new Vector3(lado * hr * 1.35f, hr * 0.2f, hr * 0.1f), hr * 0.12f, hr * 0.16f);
                    }
                    c.Tubo(cabeza, 2, new Vector3(0f, hr * 0.62f, -hr * 0.3f), new Vector3(0f, hr * 0.42f, hr * 1.8f), hr * 0.07f, hr * 0.04f);
                    for (int i = 0; i < 10; i++)
                    {
                        Lomo(i, i % 2 == 0 ? 1 : 2, 0.62f, 0.46f, 0.5f);
                        Lomo(i, 2, 0.36f, 0.3f, 0.95f, 1f);
                        Lomo(i, 2, 0.36f, 0.3f, 0.95f, -1f);
                    }
                    break;
                }
                case "serpientes-05":   // manchas redondas, ojos y narinas en lo alto de la cabeza y franja ocular
                    for (int i = 0; i < N - 1; i++)
                    {
                        Lomo(i, 2, 0.5f, 0.3f, 0.25f, 0.55f);
                        Lomo(i, 2, 0.5f, 0.3f, 0.75f, -0.55f);
                    }
                    for (int lado = -1; lado <= 1; lado += 2)
                    {
                        c.Elip(cabeza, 1, Vector3.one * hr * 0.3f, new Vector3(lado * hr * 0.5f, hr * 0.6f, hr * 1.2f));
                        c.Elip(cabeza, 2, Vector3.one * hr * 0.17f, new Vector3(lado * hr * 0.58f, hr * 0.82f, hr * 1.3f));
                        c.Elip(cabeza, 2, Vector3.one * hr * 0.12f, new Vector3(lado * hr * 0.2f, hr * 0.62f, hr * 1.85f));
                        c.Tubo(cabeza, 2, new Vector3(lado * hr * 0.62f, hr * 0.55f, hr * 1.1f), new Vector3(lado * hr * 0.88f, hr * 0.05f, -hr * 0.1f), hr * 0.1f, hr * 0.16f);
                    }
                    break;
                case "serpientes-06":   // hocico negro romo y anillos amarillos finos entre rojo y negro
                    c.Elip(cabeza, 2, new Vector3(hr * 0.9f, hr * 0.72f, hr * 0.8f), new Vector3(0f, 0f, hr * 1.25f));
                    c.Elip(cabeza, 1, new Vector3(hr * 0.93f, hr * 0.75f, hr * 0.28f), new Vector3(0f, 0f, hr * 0.45f));
                    for (int i = 0; i < N; i++)
                    {
                        float r0 = Radio(f, i), dr = Radio(f, i + 1) - r0;
                        c.Tubo(s[i], 1, new Vector3(0f, dr * 0.9f, -seg * 0.82f), new Vector3(0f, dr * 1.08f, -seg * 1.1f), r0 * 1.06f, r0 * 1.06f);
                    }
                    break;
                case "serpientes-07":   // hocico largo en punta, raya amarilla al costado y ojos saltones
                    c.Tubo(cabeza, 0, new Vector3(0f, 0f, hr * 1.5f), new Vector3(0f, hr * 0.05f, hr * 4.4f), hr * 0.55f, 0f);
                    for (int lado = -1; lado <= 1; lado += 2)
                    {
                        c.Elip(cabeza, 1, Vector3.one * hr * 0.34f, new Vector3(lado * hr * 0.66f, hr * 0.26f, hr * 1.2f));
                        c.Elip(cabeza, 2, new Vector3(hr * 0.08f, hr * 0.09f, hr * 0.26f), new Vector3(lado * hr * 1.0f, hr * 0.26f, hr * 1.22f));
                    }
                    for (int i = 0; i < N - 2; i++)
                    {
                        float r0 = Radio(f, i), r1 = Radio(f, i + 1);
                        for (int lado = -1; lado <= 1; lado += 2)
                            c.Tubo(s[i], 1, new Vector3(lado * r0 * 0.85f, -r0 * 0.2f, 0f), new Vector3(lado * r1 * 0.85f, r1 - r0 - r1 * 0.2f, -seg), r0 * 0.3f, r1 * 0.3f);
                    }
                    break;
                case "serpientes-08":   // cabeza ancha y chata, parches claros irregulares
                    Hoja(1.15f, 0.32f, 2.0f);
                    for (int i = 0; i < N - 1; i++)
                    {
                        Lomo(i, 2, i % 3 == 0 ? 0.85f : 0.6f, i % 2 == 0 ? 0.48f : 0.32f, 0.45f);
                        Lomo(i, 2, 0.42f, 0.26f, 0.8f, i % 2 == 0 ? 1f : -1f);
                        if (i % 3 == 0) Lomo(i, 0, 0.3f, 0.2f, 0.45f);
                    }
                    for (int lado = -1; lado <= 1; lado += 2)
                        c.Tubo(cabeza, 2, new Vector3(lado * hr * 0.4f, hr * 0.42f, hr * 1.75f), new Vector3(lado * hr * 0.9f, hr * 0.2f, -hr * 0.1f), hr * 0.08f, hr * 0.14f);
                    break;
            }
        }

        // ------------------------------------------------------------ posturas
        // Ojo: Cadena.Aplicar recalcula p.Apoyado (despues del gesto) a partir de Erguir, Enroscar y OndaVertical.
        // Para que un apoyo levantado no cuente como apoyado hay que mover esos valores, no la marca.

        // Cuello erguido por encima de lo que da 'Erguir': los tramos 1..3 bajan 'grados' hacia atras, el 4 la mitad,
        // y el cuerpo sube lo que hace falta para que la parte trasera siga en el piso.
        static void Alzar(FichaAnimal f, Postura p, float grados)
        {
            p.Erguir = 0.05f;   // minimo que libera los dos apoyos delanteros
            p.Girar("s1", -grados);
            p.Girar("s4", grados * 0.5f);
            p.Girar("s5", grados * 0.5f);
            float sube = Tramo(f) * (3f * Mathf.Sin(grados * Mathf.Deg2Rad) + Mathf.Sin(grados * 0.5f * Mathf.Deg2Rad));
            p.Desplazar("cabeza", 0f, sube / Unidad(f), 0f);
        }

        // Levanta la cabeza de un animal enroscado: solo el tramo 1 baja 'grados' y el 2 deshace ese giro visto desde su
        // propio rumbo (en el ovillo cada tramo gira ~46 grados; con un simple +grados el cuerpo entero quedaria torcido).
        static void Asomar(FichaAnimal f, Postura p, float grados)
        {
            float rumbo = 46f * p.Enroscar;
            var e = (Quaternion.Euler(0f, rumbo, 0f) * Quaternion.Euler(grados, 0f, 0f) * Quaternion.Euler(0f, -rumbo, 0f)).eulerAngles;
            p.Girar("s1", -grados);
            p.Girar("s2", Mathf.DeltaAngle(0f, e.x), Mathf.DeltaAngle(0f, e.y), Mathf.DeltaAngle(0f, e.z));
            p.Desplazar("cabeza", 0f, Tramo(f) * Mathf.Sin(grados * Mathf.Deg2Rad) / Unidad(f), 0f);
        }

        // Punta de la cola en alto. El tramo 11 lleva un apoyo: solo se levanta si el cuerpo esta enroscado.
        static void Cola(Postura p, float grados)
        {
            if (p.Enroscar >= 0.1f) { p.Girar("s11", grados * 0.45f); p.Girar("s12", grados * 0.55f); }
            else p.Girar("s12", grados);
        }

        // Postura de reposo propia (la comparten quieto, los clips comunes y el gesto). k: cuanto se aplica.
        static void Reposo(FichaAnimal f, Postura p, float k)
        {
            switch (f.Id)
            {
                case "serpientes-01":
                    Alzar(f, p, 62f * k); p.Onda = 9f; p.Cabeza += 4f; break;
                case "serpientes-02":
                    p.Enroscar = 0.92f * k; Cola(p, 135f * k); Asomar(f, p, 26f * k); p.Cabeza += 6f; break;
                case "serpientes-07":
                    Alzar(f, p, 38f * k); p.Onda = 14f; p.Cabeza += 3f; break;
                case "serpientes-08":
                    p.Enroscar = 0.95f * k; // segundo piso: la cola sube encima del primer anillo
                    p.Desplazar("s8", 0f, Radio(f, 0) * 0.55f * k / Unidad(f), 0f); p.Desplazar("s9", 0f, Radio(f, 0) * 0.75f * k / Unidad(f), 0f); p.Cabeza += 8f; p.CabezaGiro *= 0.3f; break;
                case "serpientes-03":
                    p.Onda = 44f; break;
                case "serpientes-04":
                    p.Onda = 15f; p.Erguir = 0.04f; break;
                case "serpientes-05":
                    p.Onda = 40f; break;
            }
        }

        public override void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p)
        {
            if (clip == Clips.Morir) return;
            bool marcha = clip == Clips.Caminar || clip == Clips.Correr;
            if (marcha)
            {
                // en marcha se desenrosca; la cobra y la latigo conservan parte del cuello en alto
                if (f.Id == "serpientes-01") { Alzar(f, p, 34f); p.Onda = 16f; }
                else if (f.Id == "serpientes-07") { Alzar(f, p, 18f); p.Onda = clip == Clips.Correr ? 32f : 24f; }
                else if (f.Id == "serpientes-02") Cola(p, 50f);
                else if (f.Id == "serpientes-03") p.Onda = clip == Clips.Correr ? 58f : 50f;
                return;
            }
            if (clip == Clips.Atacar)
            {
                Marchas.Ataque(t, out var prep, out var golpe);
                if (f.Id == "serpientes-01") { Alzar(f, p, 62f - 34f * golpe); p.Onda = 9f; }
                else if (f.Id == "serpientes-02" || f.Id == "serpientes-08") { p.Enroscar = 0.92f * (1f - golpe); if (f.Id == "serpientes-02") Cola(p, 135f); }
                else if (f.Id == "serpientes-07") { Alzar(f, p, 38f - 26f * golpe); p.Onda = 14f; }
                return;
            }
            if (clip == CuerpoAnimal.Reaccion)
            {
                if (f.Reaccion == "sumerge") p.Dy = -0.02f / Unidad(f);   // apenas bajo la superficie: mas hunde los apoyos
                else if (f.Id == "serpientes-01") Reposo(f, p, 1f);
                else if (f.Id == "serpientes-02")   // aviso: enroscada, cabeza atras y cascabel sonando
                {
                    Reposo(f, p, 1f);
                    p.Girar("s12", 0f, 26f * Marchas.Seno(t * 1.9f), 22f * Marchas.Seno(t * 1.9f));
                    p.Girar("s11", 0f, 12f * Marchas.Seno(t * 1.9f - 0.2f));
                    p.Cabeza += -16f;
                }
                else if (f.Id == "serpientes-08")   // aprieta el ovillo y mete la cabeza
                {
                    Reposo(f, p, 1f);
                    float k = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f / 1.6f);
                    p.Enroscar += 0.15f * k; p.Cabeza += 22f * k; p.CabezaGiro += 40f * k;
                }
                else if (f.Id == "serpientes-04")   // inmovil, pero con el cuello recogido en S, listo para lanzarse
                {
                    Reposo(f, p, 1f);
                    p.Giro += 14f; p.Cabeza += -20f; p.Dz += -0.2f;
                }
                return;
            }
            Reposo(f, p, 1f);
        }

        // ------------------------------------------------------------ gestos propios
        public override void Gesto(FichaAnimal f, string clip, float t, Postura p)
        {
            const float Ciclo = 1f / 3.2f;
            Reposo(f, p, 1f);
            switch (clip)
            {
                case "bambolear_capucha":   // sigue a la flauta: la capucha se hamaca de lado a lado y la cabeza acompaña
                {
                    float a = Marchas.Seno(t * 2f * Ciclo), b = Marchas.Seno(t * 2f * Ciclo - 0.18f);
                    p.Girar("s1", 0f, 0f, 18f * a); p.Girar("s2", 0f, 0f, -8f * a); p.Girar("s3", 0f, 0f, -6f * b);
                    p.Desplazar("cabeza", Tramo(f) * 1.4f * a / Unidad(f), 0f, 0f);
                    p.CabezaGiro += -22f * b; p.CabezaAlabeo += 16f * a;
                    break;
                }
                case "sacudir_cascabel":   // la cola vibra rapido y la cabeza apunta, echandose atras
                {
                    float v = Marchas.Seno(t * 6f * Ciclo), k = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f * Ciclo);
                    p.Girar("s11", 14f * Marchas.Seno(t * 6f * Ciclo - 0.2f), 16f * v);
                    p.Girar("s12", 0f, 30f * v, 24f * v);
                    p.Girar("s10", 0f, 8f * v);
                    p.Cabeza += -26f * k; p.Boca += 30f * k; p.Dz += -0.25f * k; p.CabezaGiro += 14f * k;
                    break;
                }
                case "enterrarse_en_arena":   // ondas cortas de costillas que van de adelante a atras y la hunden
                {
                    float k = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f * Ciclo);
                    for (int i = 3; i <= N; i++) p.Girar("s" + i, 0f, 17f * Marchas.Seno(t * 5f * Ciclo - i * 0.37f) * (i % 2 == 0 ? 1f : -1f));
                    p.Desplazar("cabeza", 0f, -0.37f * f.P(1) * f.Alto * k / Unidad(f), 0f);
                    p.Cabeza += 6f * k; p.CabezaAlabeo += 18f * Marchas.Seno(t * 5f * Ciclo);
                    break;
                }
                case "bufar_inflandose":   // toma aire: recoge el cuello en S, levanta la cabeza y la suelta resoplando
                {
                    float k = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f * Ciclo), soplo = Mathf.Max(0f, -Marchas.Seno(t * Ciclo)) * Marchas.Seno(t * 4f * Ciclo);
                    p.Erguir += 0.55f * k; p.Giro += 24f * k; p.Dz += -0.5f * k;
                    p.Cabeza += -30f * k + 16f * soplo; p.Boca += 40f * Mathf.Max(0f, soplo);
                    break;
                }
                case "constrenir_presa":   // cierra un anillo sobre la presa, aprieta a pulsos y afloja
                {
                    float k = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f * Ciclo), pulso = Marchas.Seno(t * 4f * Ciclo);
                    p.Enroscar = 0.82f * k + 0.04f * pulso * k;
                    p.Cabeza += 22f * k; p.CabezaGiro += -30f * k; p.Erguir += 0.1f * k;
                    break;
                }
                case "erguir_cola_senuelo":   // esconde la cabeza, sube la cola enrulada y la agita como si fuera la cabeza
                {
                    float a = Marchas.Seno(t * 3f * Ciclo);
                    p.Enroscar = 0.3f;   // cuerpo recogido sobre la cabeza
                    p.Girar("s8", 16f);
                    p.Girar("s9", 26f, 14f * a);
                    p.Girar("s10", 30f, 30f);
                    p.Girar("s11", 26f, 40f + 18f * a);
                    p.Girar("s12", 14f, 44f + 18f * Marchas.Seno(t * 3f * Ciclo - 0.2f));
                    p.Cabeza += 14f; p.CabezaAlabeo += 40f + 8f * Marchas.Seno(t * Ciclo); p.CabezaGiro += -40f;
                    break;
                }
                case "mecerse_como_rama":   // imita una liana movida por el viento: la mitad delantera oscila despacio
                {
                    float a = Marchas.Seno(t * Ciclo), b = Marchas.Seno(t * Ciclo - 0.25f);
                    Alzar(f, p, 14f * b);
                    p.Desplazar("cabeza", Tramo(f) * 1.7f * a / Unidad(f), 0f, Tramo(f) * 1.5f * b / Unidad(f));
                    p.Girar("s1", 0f, 20f * a); p.Girar("s3", 0f, -12f * a); p.Girar("s6", 0f, -10f * a);
                    p.CabezaAlabeo += 25f * b; p.CabezaGiro += -18f * a; p.Cabeza += 8f * b;
                    break;
                }
                case "asomarse_del_ovillo":   // saca la cabeza del ovillo, mira a un lado y a otro, y se vuelve a esconder
                {
                    float k = 0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f * Ciclo);
                    Asomar(f, p, 62f * k);
                    p.Cabeza += 18f - 34f * k; p.CabezaGiro += 45f * Marchas.Seno(t * 2f * Ciclo) * k;
                    break;
                }
            }
        }
    }
}
