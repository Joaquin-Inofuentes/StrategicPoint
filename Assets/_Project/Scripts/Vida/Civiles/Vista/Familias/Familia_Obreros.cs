using UnityEngine;

namespace SP.Vida.Gente
{
    // Obreros de construccion.
    [FamiliaVida("obreros", "civiles")]
    public sealed class Familia_Obreros : FamiliaCivil
    {
        static readonly Color Metal = new Color(0.62f, 0.65f, 0.7f), Hierro = new Color(0.3f, 0.32f, 0.36f), Negro = new Color(0.08f, 0.08f, 0.09f),
            Blanco = new Color(0.93f, 0.93f, 0.9f), Madera = new Color(0.62f, 0.43f, 0.22f), Ladrillo = new Color(0.72f, 0.28f, 0.16f),
            Cemento = new Color(0.6f, 0.59f, 0.56f), Amarillo = new Color(0.95f, 0.74f, 0.08f), Verde = new Color(0.14f, 0.45f, 0.3f),
            Azul = new Color(0.18f, 0.42f, 0.8f), Arena = new Color(0.8f, 0.65f, 0.38f);

        public override void Vestir(CuerpoCivil c)
        {
            float H = c.H;
            switch (c.Ficha.Objeto)
            {
                case "cuchara":
                    c.Cilindro(Hueso.Objeto, Madera, new Vector3(0f, 0f, 0f), 0.022f, 0.12f, new Vector3(90f, 0f, 0f));
                    c.Barra(Hueso.Objeto, Metal, new Vector3(0f, 0f, 0.06f), new Vector3(0f, -0.04f, 0.11f), 0.01f);
                    c.Cono(Hueso.Objeto, Metal, new Vector3(0f, -0.045f, 0.2f), 0.075f, 0.008f, 0.2f, new Vector3(90f, 0f, 0f), 3);
                    // pared a medio levantar y balde de mezcla
                    for (int f = 0; f < 6; f++)
                        for (int i = 0; i < 4; i++)
                        {
                            if (f == 5 && i > 1) continue;
                            c.Caja(Hueso.Puesto, f % 2 == 0 ? Ladrillo : Ladrillo * 0.85f, new Vector3(-0.36f + i * 0.21f + (f % 2) * 0.05f, 0.045f + f * 0.09f, 0.34f * H), new Vector3(0.2f, 0.08f, 0.12f));
                        }
                    c.Cono(Hueso.Puesto, Hierro, new Vector3(0.45f, 0.14f, 0.2f), 0.11f, 0.15f, 0.28f);
                    c.Cilindro(Hueso.Puesto, Cemento, new Vector3(0.45f, 0.285f, 0.2f), 0.13f, 0.02f, default, 10);
                    break;
                case "martillo_neumatico":
                    {
                        // origen = entre las dos manijas; la punta llega al piso
                        float largo = c.LPierna + 0.07f * H;
                        c.Cilindro(Hueso.Objeto, Negro, Vector3.zero, 0.025f, 0.4f, new Vector3(0f, 0f, 90f));
                        c.Caja(Hueso.Objeto, Amarillo, new Vector3(0f, -0.17f, 0f), new Vector3(0.14f, 0.3f, 0.14f), default, 0.03f);
                        c.Cilindro(Hueso.Objeto, Hierro, new Vector3(0f, -0.4f, 0f), 0.055f, 0.18f);
                        c.Cilindro(Hueso.Objeto, Metal, new Vector3(0f, -(0.48f + largo) * 0.5f, 0f), 0.025f, largo - 0.48f);
                        c.Barra(Hueso.Objeto, Negro, new Vector3(0.07f, -0.1f, 0f), new Vector3(0.28f, -largo + 0.1f, -0.15f), 0.022f);
                        c.AgarreI = new Vector3(-0.17f, 0f, 0f); c.AgarreD = new Vector3(0.17f, 0f, 0f);
                        for (int i = 0; i < 7; i++)
                        {
                            float a = i * 0.9f;
                            c.Caja(Hueso.Puesto, i % 2 == 0 ? Cemento : Cemento * 0.75f, new Vector3(Mathf.Cos(a) * 0.3f, 0.035f, 0.27f * H + Mathf.Sin(a) * 0.22f), new Vector3(0.2f, 0.07f, 0.15f), new Vector3(8f, i * 47f, 6f));
                        }
                        break;
                    }
                case "rodillo":
                    // +Z = a lo largo del palo (porte hombro lo levanta)
                    c.Cilindro(Hueso.Objeto, Madera, new Vector3(0f, 0f, 0.28f), 0.018f, 0.92f, new Vector3(90f, 0f, 0f));
                    c.Barra(Hueso.Objeto, Metal, new Vector3(0f, 0f, 0.74f), new Vector3(0.17f, 0f, 0.82f), 0.012f);
                    c.Barra(Hueso.Objeto, Metal, new Vector3(0.17f, 0f, 0.82f), new Vector3(0.14f, 0f, 0.86f), 0.012f);
                    c.Cilindro(Hueso.Objeto, Azul, new Vector3(0f, 0f, 0.86f), 0.065f, 0.3f, new Vector3(0f, 0f, 90f), 12);
                    c.AgarreI = new Vector3(0f, 0f, 0.24f); c.AgarreD = new Vector3(0f, 0f, -0.04f);
                    // columna angosta (deja ver al pintor), pintada hasta media altura, y lata
                    c.Caja(Hueso.Puesto, Blanco * 0.85f, new Vector3(0f, 1.15f, 0.89f), new Vector3(0.22f, 2.3f, 0.14f), default, 0.01f);
                    c.Caja(Hueso.Puesto, Azul, new Vector3(0f, 0.55f, 0.89f), new Vector3(0.23f, 1.1f, 0.15f));
                    c.Caja(Hueso.Puesto, Cemento, new Vector3(0f, 0.04f, 0.89f), new Vector3(0.36f, 0.08f, 0.26f), default, 0.01f);
                    c.Cilindro(Hueso.Puesto, Metal, new Vector3(0.5f, 0.12f, 0.28f), 0.12f, 0.24f, default, 12);
                    c.Cilindro(Hueso.Puesto, Azul, new Vector3(0.5f, 0.245f, 0.28f), 0.105f, 0.012f, default, 12);
                    break;
                case "pinza_soldar":
                    {
                        c.Cilindro(Hueso.Objeto, Negro, new Vector3(0f, 0f, 0f), 0.028f, 0.14f, new Vector3(90f, 0f, 0f));
                        c.Caja(Hueso.Objeto, Amarillo, new Vector3(0f, 0f, 0.09f), new Vector3(0.05f, 0.04f, 0.06f));
                        c.Barra(Hueso.Objeto, Metal, new Vector3(0f, 0f, 0.1f), new Vector3(0f, -0.08f, 0.24f), 0.006f);
                        c.Barra(Hueso.Objeto, Negro, new Vector3(0f, 0f, -0.07f), new Vector3(0.06f, -0.3f, -0.18f), 0.014f);
                        // careta de soldar: se lleva siempre baja
                        float r = c.HCabeza * 0.5f;
                        c.Caja(Hueso.Cabeza, Hierro, new Vector3(0f, r * 0.95f, r * 0.98f), new Vector3(r * 1.7f, r * 1.9f, r * 0.3f), default, r * 0.12f);
                        c.Caja(Hueso.Cabeza, new Color(0.1f, 0.55f, 0.45f), new Vector3(0f, r * 1.12f, r * 1.15f), new Vector3(r * 0.95f, r * 0.42f, r * 0.08f));
                        c.Aro(Hueso.Cabeza, Negro, new Vector3(0f, r * 1.4f, 0f), r * 0.98f, r * 0.14f);
                        // viga doble T sobre dos tacos, con chispas
                        float y = H * 0.27f, z = 0.34f * H;
                        for (int i = -1; i <= 1; i += 2) c.Caja(Hueso.Puesto, Madera, new Vector3(i * 0.42f, (y - 0.07f) * 0.5f, z), new Vector3(0.1f, y - 0.07f, 0.22f));
                        c.Caja(Hueso.Puesto, Ladrillo * 0.7f, new Vector3(0f, y - 0.06f, z), new Vector3(1.15f, 0.025f, 0.16f));
                        c.Caja(Hueso.Puesto, Ladrillo * 0.6f, new Vector3(0f, y, z), new Vector3(1.15f, 0.1f, 0.03f));
                        c.Caja(Hueso.Puesto, Ladrillo * 0.7f, new Vector3(0f, y + 0.06f, z), new Vector3(1.15f, 0.025f, 0.16f));
                        for (int i = 0; i < 6; i++)
                        {
                            float a = i * 1.1f;
                            c.Barra(Hueso.Puesto, new Color(1f, 0.85f, 0.3f), new Vector3(0.02f, y + 0.08f, z - 0.05f), new Vector3(0.02f + Mathf.Cos(a) * 0.1f, y + 0.09f + Mathf.Sin(a) * 0.08f, z - 0.08f), 0.005f);
                        }
                        c.Esfera(Hueso.Puesto, Blanco, new Vector3(0.02f, y + 0.08f, z - 0.05f), 0.022f, null, 6);
                        c.Caja(Hueso.Puesto, Azul * 0.7f, new Vector3(-0.55f, 0.14f, 0.05f), new Vector3(0.22f, 0.28f, 0.2f), default, 0.02f);
                        break;
                    }
                case "planos":
                    c.Cilindro(Hueso.Objeto, Azul, new Vector3(0f, 0f, 0.08f), 0.045f, 0.55f, new Vector3(90f, 0f, 0f), 10);
                    c.Cilindro(Hueso.Objeto, Blanco, new Vector3(0f, 0f, 0.36f), 0.047f, 0.03f, new Vector3(90f, 0f, 0f), 10);
                    c.Cilindro(Hueso.Objeto, Blanco, new Vector3(0f, 0f, -0.2f), 0.047f, 0.03f, new Vector3(90f, 0f, 0f), 10);
                    // mesa de obra con el plano abierto y un casco de repuesto
                    c.Caja(Hueso.Puesto, Madera, new Vector3(0f, H * 0.5f, 0.3f * H), new Vector3(0.9f, 0.04f, 0.42f));
                    for (int i = -1; i <= 1; i += 2) c.Barra(Hueso.Puesto, Madera * 0.8f, new Vector3(i * 0.42f, 0f, 0.3f * H + 0.12f), new Vector3(i * 0.36f, H * 0.5f, 0.3f * H), 0.025f);
                    for (int i = -1; i <= 1; i += 2) c.Barra(Hueso.Puesto, Madera * 0.8f, new Vector3(i * 0.42f, 0f, 0.3f * H - 0.12f), new Vector3(i * 0.36f, H * 0.5f, 0.3f * H), 0.025f);
                    c.Caja(Hueso.Puesto, Azul, new Vector3(-0.05f, H * 0.5f + 0.024f, 0.3f * H), new Vector3(0.55f, 0.006f, 0.34f));
                    for (int i = -1; i <= 1; i++) c.Caja(Hueso.Puesto, Blanco, new Vector3(-0.05f + i * 0.14f, H * 0.5f + 0.029f, 0.3f * H), new Vector3(0.012f, 0.003f, 0.28f));
                    c.Esfera(Hueso.Puesto, Amarillo, new Vector3(0.34f, H * 0.5f + 0.05f, 0.3f * H), 0.09f, new Vector3(1f, 0.7f, 1f), 10);
                    break;
                case "carretilla":
                    {
                        // origen = entre las manijas; rueda adelante apoyada en el piso
                        float piso = -(c.LPierna + 0.02f * H);
                        var rueda = new Vector3(0f, piso + 0.13f, 0.82f);
                        for (int i = -1; i <= 1; i += 2)
                        {
                            c.Barra(Hueso.Objeto, Hierro, new Vector3(i * 0.2f, 0f, -0.03f), new Vector3(i * 0.07f, rueda.y, rueda.z), 0.022f);
                            c.Barra(Hueso.Objeto, Hierro, new Vector3(i * 0.17f, -0.07f, 0.22f), new Vector3(i * 0.19f, piso + 0.04f, 0.2f), 0.02f);
                        }
                        c.Cilindro(Hueso.Objeto, Negro, rueda, 0.13f, 0.08f, new Vector3(0f, 0f, 90f), 14);
                        c.Caja(Hueso.Objeto, Verde, new Vector3(0f, -0.11f, 0.45f), new Vector3(0.4f, 0.05f, 0.46f));
                        for (int i = -1; i <= 1; i += 2) c.Caja(Hueso.Objeto, Verde, new Vector3(i * 0.23f, -0.01f, 0.46f), new Vector3(0.03f, 0.22f, 0.56f), new Vector3(0f, 0f, -i * 16f));
                        c.Caja(Hueso.Objeto, Verde, new Vector3(0f, -0.01f, 0.73f), new Vector3(0.46f, 0.22f, 0.03f), new Vector3(28f, 0f, 0f));
                        c.Caja(Hueso.Objeto, Verde, new Vector3(0f, -0.02f, 0.2f), new Vector3(0.44f, 0.18f, 0.03f), new Vector3(-12f, 0f, 0f));
                        for (int i = 0; i < 6; i++)
                            c.Caja(Hueso.Objeto, i % 2 == 0 ? Ladrillo : Cemento, new Vector3(-0.12f + (i % 3) * 0.12f, -0.03f + (i / 3) * 0.04f, 0.36f + (i % 4) * 0.09f), new Vector3(0.15f, 0.09f, 0.12f), new Vector3(i * 23f, i * 51f, 0f));
                        c.AgarreI = new Vector3(-0.2f, 0f, 0f); c.AgarreD = new Vector3(0.2f, 0f, 0f);
                        c.Esfera(Hueso.Puesto, Cemento * 0.8f, new Vector3(0f, 0.02f, 0.27f * H + 1.08f), 0.3f, new Vector3(1.2f, 0.55f, 0.9f), 9);
                        break;
                    }
                case "serrucho":
                    {
                        c.Caja(Hueso.Objeto, Madera * 0.7f, Vector3.zero, new Vector3(0.035f, 0.11f, 0.07f), default, 0.01f);
                        c.Caja(Hueso.Objeto, Metal, new Vector3(0f, -0.015f, 0.25f), new Vector3(0.008f, 0.1f, 0.44f));
                        for (int i = 0; i < 8; i++) c.Caja(Hueso.Objeto, Metal, new Vector3(0f, -0.065f, 0.07f + i * 0.052f), new Vector3(0.007f, 0.022f, 0.022f), new Vector3(45f, 0f, 0f));
                        float y = H * 0.42f, z = 0.27f * H;
                        for (int j = -1; j <= 1; j += 2)
                        {
                            float x = j * 0.34f;
                            c.Caja(Hueso.Puesto, Madera * 0.8f, new Vector3(x, y - 0.08f, z), new Vector3(0.08f, 0.07f, 0.34f));
                            for (int i = -1; i <= 1; i += 2) c.Barra(Hueso.Puesto, Madera * 0.8f, new Vector3(x + j * 0.05f, 0f, z + i * 0.2f), new Vector3(x, y - 0.1f, z + i * 0.1f), 0.028f);
                        }
                        c.Caja(Hueso.Puesto, Madera, new Vector3(-0.05f, y - 0.02f, z), new Vector3(1.05f, 0.05f, 0.2f));
                        c.Esfera(Hueso.Puesto, Arena, new Vector3(0.12f, 0.01f, z), 0.13f, new Vector3(1.3f, 0.3f, 1f), 8);
                        break;
                    }
                case "pala":
                    {
                        // origen = empunadura de arriba; la hoja baja hasta el piso
                        float largo = c.LPierna + 0.1f * H;
                        c.Cilindro(Hueso.Objeto, Madera, new Vector3(0f, -(largo - 0.22f) * 0.5f + 0.03f, 0f), 0.02f, largo - 0.16f);
                        c.Cilindro(Hueso.Objeto, Negro, new Vector3(0f, 0.09f, 0f), 0.022f, 0.13f, new Vector3(0f, 0f, 90f));
                        c.Caja(Hueso.Objeto, Hierro, new Vector3(0f, -largo + 0.12f, 0f), new Vector3(0.21f, 0.24f, 0.025f), default, 0.008f);
                        c.AgarreD = Vector3.zero; c.AgarreI = new Vector3(0f, -0.3f, 0f);
                        c.Cono(Hueso.Puesto, Arena, new Vector3(0.05f, 0.11f, 0.62f), 0.32f, 0.03f, 0.22f, default, 12);
                        c.Cono(Hueso.Puesto, Arena * 0.9f, new Vector3(-0.66f, 0.07f, 0.1f), 0.22f, 0.02f, 0.14f, default, 10);
                        break;
                    }
            }
        }

        // Interpolacion suave entre claves (u, punto) de un ciclo 0..1; la primera y la ultima deben coincidir.
        static readonly float[] En0 = { 0f, 0.25f, 0.45f, 0.62f, 0.7f, 0.78f, 0.86f, 1f };
        static readonly float[] En1 = { 0f, 0.28f, 0.45f, 0.7f, 0.8f, 1f };
        static readonly Vector3[] Angulos = { new Vector3(-38f, 0f, 0f), new Vector3(-48f, 4f, 0f), new Vector3(-64f, -5f, 0f), new Vector3(-96f, -68f, 0f), new Vector3(-100f, -72f, 0f), new Vector3(-38f, 0f, 0f) };
        // Claves que cambian con la pose: se escriben sobre un arreglo fijo de cada largo (se piden en cada cuadro).
        static readonly Vector3[] seis = new Vector3[6], ocho = new Vector3[8];
        static Vector3[] V(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 e, Vector3 f) { seis[0] = a; seis[1] = b; seis[2] = c; seis[3] = d; seis[4] = e; seis[5] = f; return seis; }
        static Vector3[] V(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 e, Vector3 f, Vector3 g, Vector3 h) { ocho[0] = a; ocho[1] = b; ocho[2] = c; ocho[3] = d; ocho[4] = e; ocho[5] = f; ocho[6] = g; ocho[7] = h; return ocho; }
        static Vector3 Claves(float u, float[] en, Vector3[] v)
        {
            int i = 0;
            while (i < en.Length - 2 && u >= en[i + 1]) i++;
            return Vector3.Lerp(v[i], v[i + 1], Pose.Rampa(u, en[i], en[i + 1]));
        }

        public override void Rutina(CuerpoCivil c, Pose p, float t)
        {
            float H = c.H;
            p.puesto = true;
            switch (c.Ficha.Rutina)
            {
                case "pegar_ladrillo":
                    {
                        // carga mezcla del balde, la extiende sobre la hilada y golpea dos veces
                        float u = Pose.Ciclo(t, 4f);
                        float[] en = En0;
                        Vector3 balde = new Vector3(0.24f, 0.32f, 0.14f), pared = new Vector3(0.1f, 0.47f, 0.27f), fin = new Vector3(-0.08f, 0.47f, 0.27f), alto = new Vector3(-0.04f, 0.56f, 0.25f);
                        var d = Claves(u, en, V(balde, balde + Vector3.up * 0.03f, pared, fin, alto, fin, alto, balde));
                        float abajo = 1f - Pose.Rampa(u, 0.2f, 0.45f) + Pose.Rampa(u, 0.86f, 1f);
                        p.bajar = 0.04f + 0.16f * abajo; p.inclinar = 14f + 16f * abajo; p.girar = 6f + 22f * abajo - 14f * Pose.Rampa(u, 0.45f, 0.62f) * (1f - abajo);
                        p.cabezaX = 20f; p.cabezaY = 18f * abajo;
                        p.ManoD(d.x, d.y, d.z); p.ManoI(-0.14f, 0.5f, 0.24f);
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero; p.objetoGiro = new Vector3(10f, -25f * (1f - abajo), 0f);
                        break;
                    }
                case "romper_losa":
                    {
                        float golpe = Pose.Onda(t, 0.5f);
                        float carga = Pose.Vaiven(t, 4f);
                        p.bajar = 0.08f + 0.04f * carga + 0.012f * golpe; p.inclinar = 13f + 9f * carga + 2.5f * golpe; p.cabezaX = 14f - 7f * golpe; p.ladear = 2.5f * Pose.Onda(t, 1f);
                        p.pieI = new Vector3(-0.07f, 0f, 0.02f); p.pieD = new Vector3(0.07f, 0f, -0.02f);
                        float y = c.LPierna / H + 0.07f + 0.014f * golpe;
                        p.Objeto(new Vector3(0.015f * Pose.Onda(t, 4f), y - 0.01f, 0.23f), new Vector3(0f, 0f, 2f * Pose.Onda(t, 0.5f, 0.25f)));
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-1f, -0.3f, -0.2f); p.poloD = new Vector3(1f, -0.3f, -0.2f);
                        break;
                    }
                case "pintar_rodillo":
                    {
                        // pasadas largas de arriba abajo mientras se corre de un lado al otro
                        float s = Pose.Onda(t, 2f), lado = Pose.Onda(t, 4f);
                        p.caderaX = 0.025f * lado; p.girar = 9f * lado; p.inclinar = -2f - 5f * s; p.cabezaX = -6f - 17f * s; p.bajar = 0.07f - 0.05f * s;
                        p.pieI = new Vector3(-0.04f, 0f, 0.05f); p.pieD = new Vector3(0.04f, 0f, -0.04f);
                        // el rodillo queda apoyado en la cara de la columna (z = 0.82 m): la empunadura avanza o retrocede con el angulo
                        float a = 48f + 14f * s;
                        p.Objeto(new Vector3(0.015f * lado, 0.6f + 0.09f * s, (0.755f - 0.86f * Mathf.Cos(a * Mathf.Deg2Rad)) / H), new Vector3(-a, 3f * lado, 0f));
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-1f, -0.7f, 0f); p.poloD = new Vector3(1f, -0.7f, -0.2f);
                        break;
                    }
                case "soldar_viga":
                    {
                        // cordon lento de izquierda a derecha, con temblor corto del electrodo
                        float x = Pose.Onda(t, 4f), tiembla = Pose.Onda(t, 0.5f);
                        p.bajar = 0.34f; p.inclinar = 25f + 4f * Pose.Onda(t, 2f); p.girar = 14f * x; p.cabezaX = 20f; p.cabezaY = 14f * x;
                        p.pieI = new Vector3(-0.06f, 0f, 0.07f); p.pieD = new Vector3(0.05f, 0f, -0.09f);
                        float y = (H * 0.27f + 0.16f) / H;
                        p.ManoD(0.05f + 0.1f * x, y + 0.007f * tiembla, 0.2f); p.ManoI(-0.14f + 0.04f * x, y - 0.03f, 0.25f);
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero; p.objetoGiro = new Vector3(6f, -8f, 0f);
                        break;
                    }
                case "revisar_planos":
                    {
                        // recorre el plano con el dedo, se endereza y senala la obra con el rollo
                        float u = Pose.Ciclo(t, 4f);
                        float arriba = Pose.Rampa(u, 0.3f, 0.64f) - Pose.Rampa(u, 0.74f, 1f);
                        float dedo = Mathf.Sin(u * Mathf.PI * 2f * 4f);
                        p.inclinar = Mathf.Lerp(21f, -5f, arriba); p.cabezaX = Mathf.Lerp(24f, -14f, arriba); p.girar = 20f * arriba; p.cabezaY = Mathf.Lerp(6f * dedo, 18f, arriba);
                        var i = Vector3.Lerp(new Vector3(-0.09f + 0.035f * dedo, 0.55f, 0.24f), new Vector3(-0.2f, 0.52f, 0.02f), arriba);
                        var d = Vector3.Lerp(new Vector3(0.17f, 0.57f, 0.2f), new Vector3(0.34f, 0.81f + 0.025f * Pose.Onda(t, 0.5f), 0.23f), arriba);
                        p.ManoI(i.x, i.y, i.z); p.ManoD(d.x, d.y, d.z); p.poloD = new Vector3(0.7f, -1f, -0.4f);
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero; p.objetoGiro = new Vector3(Mathf.Lerp(0f, -35f, arriba), Mathf.Lerp(-55f, 36f, arriba), 0f);
                        break;
                    }
                case "volcar_carretilla":
                    {
                        // empuja un tramo, levanta las manijas, sacude y la baja
                        float u = Pose.Ciclo(t, 4f);
                        float va = Pose.Rampa(u, 0f, 0.25f) - Pose.Rampa(u, 0.75f, 1f);
                        float vuelco = Pose.Rampa(u, 0.3f, 0.5f) - Pose.Rampa(u, 0.62f, 0.8f);
                        float ang = 30f * vuelco + 3f * Pose.Onda(t, 0.5f) * vuelco;
                        var giro = new Vector3(ang, 0f, 0f);
                        var local = new Vector3(0f, -(c.LPierna + 0.02f * H) + 0.13f, 0.82f);
                        var rueda = new Vector3(0f, 0.13f, 0.82f + H * (0.19f + 0.09f * va));
                        var pos = (rueda - Quaternion.Euler(giro) * local) / H;
                        p.caderaZ = 0.09f * va - 0.02f + 0.04f * vuelco; p.inclinar = 24f - 12f * vuelco; p.bajar = 0.13f - 0.11f * vuelco; p.cabezaX = -8f + 26f * vuelco;
                        p.pieI = new Vector3(-0.03f, 0.035f * Mathf.Max(0f, Pose.Onda(t, 1f)) * (1f - vuelco), 0.09f * va + 0.04f);
                        p.pieD = new Vector3(0.03f, 0.035f * Mathf.Max(0f, -Pose.Onda(t, 1f)) * (1f - vuelco), 0.09f * va - 0.08f);
                        p.Objeto(pos, giro);
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-1f, 0f, -0.6f); p.poloD = new Vector3(1f, 0f, -0.6f);
                        break;
                    }
                case "serruchar_tablon":
                    {
                        float s = Pose.Onda(t, 0.8f);
                        p.inclinar = 27f + 5f * s; p.girar = -8f + 9f * s; p.cabezaX = 14f; p.cabezaY = -6f - 5f * Pose.Onda(t, 4f);
                        p.bajar = 0.1f; p.pieI = new Vector3(-0.03f, 0f, 0.1f); p.pieD = new Vector3(0.05f, 0f, -0.14f);
                        float y = (H * 0.42f + 0.14f) / H;
                        p.ManoD(0.08f, y - 0.035f * s, 0.18f + 0.1f * s); p.poloD = new Vector3(0.7f, 0.2f, -1f);
                        p.ManoI(-0.17f, H * 0.42f / H + 0.02f, 0.25f);
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero; p.objetoGiro = new Vector3(34f, -10f, 0f);
                        break;
                    }
                case "palear_mezcla":
                    {
                        // clava al frente, levanta y revolea la palada hacia la izquierda
                        float u = Pose.Ciclo(t, 2f);
                        float[] en = En1;
                        // claves: x,y,z de la empunadura y angulos (cabeceo, rumbo) de la pala
                        var clava = new Vector3(0.07f, 0.55f, 0.1f); var carga = new Vector3(0.09f, 0.52f, 0.05f);
                        var tira = new Vector3(0.02f, 0.6f, 0.15f);
                        var pos = Claves(u, en, V(clava, carga, new Vector3(0.1f, 0.58f, 0.08f), tira, tira, clava));
                        var ang = Claves(u, en, Angulos);
                        float hundido = 1f - Pose.Rampa(u, 0.3f, 0.5f) + Pose.Rampa(u, 0.82f, 1f);
                        p.bajar = 0.07f + 0.15f * hundido; p.inclinar = 8f + 24f * hundido; p.girar = ang.y * 0.65f; p.cabezaY = ang.y * 0.25f; p.cabezaX = 14f * hundido;
                        p.pieI = new Vector3(-0.07f, 0f, 0.07f); p.pieD = new Vector3(0.06f, 0f, -0.07f);
                        p.Objeto(pos, new Vector3(ang.x, ang.y, 0f));
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-1f, -0.5f, -0.3f); p.poloD = new Vector3(1f, -0.3f, -0.8f);
                        break;
                    }
            }
        }
    }
}
