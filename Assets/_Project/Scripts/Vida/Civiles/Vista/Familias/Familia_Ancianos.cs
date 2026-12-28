using UnityEngine;

namespace SP.Vida.Gente
{
    // Gente grande: bastón, tejido, ajedrez, palomas, andador, radio, macetas y mate.
    [FamiliaVida("ancianos", "civiles")]
    public sealed class Familia_Ancianos : FamiliaCivil
    {
        static readonly Color Metal = new Color(0.66f, 0.69f, 0.74f), Negro = new Color(0.08f, 0.08f, 0.09f), Blanco = new Color(0.93f, 0.93f, 0.9f),
            Rojo = new Color(0.78f, 0.14f, 0.1f), Madera = new Color(0.45f, 0.28f, 0.14f), Claro = new Color(0.82f, 0.66f, 0.4f),
            Verde = new Color(0.22f, 0.5f, 0.24f), Barro = new Color(0.7f, 0.36f, 0.2f), Paloma = new Color(0.45f, 0.48f, 0.56f), Maiz = new Color(0.95f, 0.75f, 0.15f);

        public override void Vestir(CuerpoCivil c)
        {
            float H = c.H;
            switch (c.Ficha.Objeto)
            {
                case "baston":
                    {
                        // origen = puño, a la altura de la cadera: la caña llega al piso
                        float largo = c.LPierna + 0.01f * H;
                        c.Cilindro(Hueso.Objeto, Madera, new Vector3(0f, -largo * 0.5f, 0f), 0.017f, largo);
                        c.Capsula(Hueso.Objeto, Madera * 0.8f, new Vector3(0f, 0f, 0.035f), 0.024f, 0.13f, new Vector3(90f, 0f, 0f));
                        c.Cilindro(Hueso.Objeto, Negro, new Vector3(0f, -largo + 0.02f, 0f), 0.025f, 0.04f);
                        c.AgarreD = Vector3.zero;
                        break;
                    }
                case "tejido":
                    // bufanda colgando de dos agujas cruzadas, con el ovillo
                    for (int i = -1; i <= 1; i += 2)
                    {
                        c.Barra(Hueso.Objeto, Metal, new Vector3(i * 0.11f, 0f, -0.02f), new Vector3(-i * 0.09f, 0.07f, 0.05f), 0.007f);
                        c.Esfera(Hueso.Objeto, Negro, new Vector3(i * 0.11f, 0f, -0.02f), 0.014f, null, 6);
                    }
                    c.Caja(Hueso.Objeto, Rojo, new Vector3(0f, -0.07f, 0.025f), new Vector3(0.14f, 0.18f, 0.016f));
                    c.Caja(Hueso.Objeto, Blanco, new Vector3(0f, -0.1f, 0.025f), new Vector3(0.142f, 0.025f, 0.018f));
                    c.AgarreI = new Vector3(-0.09f, 0f, 0f); c.AgarreD = new Vector3(0.09f, 0f, 0f);
                    Silla(c, H);
                    c.Esfera(Hueso.Puesto, Rojo, new Vector3(0.24f, 0.07f, 0.22f), 0.07f);
                    c.Barra(Hueso.Puesto, Rojo, new Vector3(0.22f, 0.11f, 0.22f), new Vector3(0.03f, H * 0.3f, H * 0.2f), 0.006f);
                    break;
                case "tablero":
                    // caja-tablero plegada: fina en X (bajo el brazo) y acostada sobre la mesa en la rutina
                    c.Caja(Hueso.Objeto, Madera, Vector3.zero, new Vector3(0.05f, 0.36f, 0.36f), default, 0.008f);
                    for (int i = 0; i < 4; i++)
                        for (int j = 0; j < 4; j++)
                            if ((i + j) % 2 == 0) c.Caja(Hueso.Objeto, Claro, new Vector3(-0.028f, -0.12f + i * 0.08f, -0.12f + j * 0.08f), new Vector3(0.006f, 0.08f, 0.08f));
                    Silla(c, H);
                    c.Caja(Hueso.Puesto, Madera, new Vector3(0f, H * 0.445f, H * 0.34f), new Vector3(0.56f, 0.04f, 0.46f));
                    c.Cilindro(Hueso.Puesto, Negro, new Vector3(0f, H * 0.22f, H * 0.34f), 0.035f, H * 0.44f);
                    for (int i = 0; i < 6; i++)
                    {
                        var col = i < 3 ? Blanco : Negro;
                        var pos = new Vector3(-0.13f + (i % 3) * 0.12f, H * 0.49f + 0.045f, H * 0.34f + (i < 3 ? -0.1f : 0.1f));
                        c.Cono(Hueso.Puesto, col, pos, 0.028f, 0.01f, 0.07f);
                        c.Esfera(Hueso.Puesto, col, pos + Vector3.up * 0.045f, 0.017f, null, 6);
                    }
                    break;
                case "bolsa_maiz":
                    c.Cono(Hueso.Objeto, Claro, new Vector3(0f, -0.13f, 0f), 0.11f, 0.055f, 0.17f);
                    c.Cono(Hueso.Objeto, Claro * 0.85f, new Vector3(0f, -0.025f, 0f), 0.045f, 0.075f, 0.05f);
                    c.Esfera(Hueso.Objeto, Maiz, new Vector3(0f, -0.005f, 0f), 0.06f, new Vector3(1f, 0.4f, 1f), 8);
                    for (int i = 0; i < 4; i++)
                    {
                        var pos = new Vector3(i == 0 ? -0.42f : i == 1 ? -0.12f : i == 2 ? 0.22f : 0.46f, 0.09f, i == 0 ? 0.5f : i == 1 ? 0.78f : i == 2 ? 0.66f : 0.36f);
                        float g = i * 73f;
                        var q = Quaternion.Euler(0f, g, 0f);
                        c.Esfera(Hueso.Puesto, Paloma, pos, 0.065f, new Vector3(0.85f, 0.9f, 1.3f), 8);
                        c.Esfera(Hueso.Puesto, Paloma * 0.75f, pos + q * new Vector3(0f, 0.08f, 0.07f), 0.035f, null, 6);
                        c.Caja(Hueso.Puesto, Maiz, pos + q * new Vector3(0f, 0.075f, 0.11f), new Vector3(0.015f, 0.012f, 0.03f), new Vector3(0f, g, 0f));
                        for (int j = 0; j < 3; j++) c.Esfera(Hueso.Puesto, Maiz, new Vector3(pos.x + 0.09f - j * 0.07f, 0.012f, pos.z - 0.11f + j * 0.03f), 0.012f, null, 6);
                    }
                    break;
                case "andador":
                    {
                        // origen = entre las dos manijas; las patas llegan al piso
                        float abajo = -(c.LPierna + 0.02f * H) + 0.02f;
                        for (int i = -1; i <= 1; i += 2)
                        {
                            float x = i * 0.23f;
                            c.Barra(Hueso.Objeto, Metal, new Vector3(x, 0f, -0.04f), new Vector3(x, 0f, 0.17f), 0.018f);
                            c.Cilindro(Hueso.Objeto, Negro, new Vector3(x, 0f, 0f), 0.028f, 0.11f, new Vector3(90f, 0f, 0f));
                            c.Barra(Hueso.Objeto, Metal, new Vector3(x, 0f, -0.04f), new Vector3(x * 1.1f, abajo, -0.06f), 0.018f);
                            c.Barra(Hueso.Objeto, Metal, new Vector3(x, 0f, 0.17f), new Vector3(x * 1.1f, abajo, 0.25f), 0.018f);
                            c.Cilindro(Hueso.Objeto, Negro, new Vector3(x * 1.1f, abajo, -0.06f), 0.03f, 0.04f);
                            c.Cilindro(Hueso.Objeto, Negro, new Vector3(x * 1.1f, abajo, 0.25f), 0.03f, 0.04f);
                        }
                        c.Barra(Hueso.Objeto, Metal, new Vector3(-0.23f, -0.08f, 0.2f), new Vector3(0.23f, -0.08f, 0.2f), 0.018f);
                        c.Caja(Hueso.Objeto, Rojo, new Vector3(0f, -0.18f, 0.22f), new Vector3(0.26f, 0.15f, 0.07f), default, 0.02f);
                        c.AgarreI = new Vector3(-0.23f, 0f, 0f); c.AgarreD = new Vector3(0.23f, 0f, 0f);
                        break;
                    }
                case "radio":
                    // origen = manija
                    c.Caja(Hueso.Objeto, Madera, new Vector3(0f, -0.13f, 0f), new Vector3(0.3f, 0.19f, 0.09f), default, 0.02f);
                    c.Caja(Hueso.Objeto, Claro, new Vector3(-0.06f, -0.13f, 0.048f), new Vector3(0.13f, 0.14f, 0.008f));
                    for (int i = 0; i < 3; i++) c.Caja(Hueso.Objeto, Negro, new Vector3(-0.06f, -0.17f + i * 0.04f, 0.054f), new Vector3(0.11f, 0.012f, 0.006f));
                    c.Cilindro(Hueso.Objeto, Metal, new Vector3(0.08f, -0.11f, 0.055f), 0.035f, 0.025f, new Vector3(90f, 0f, 0f), 10);
                    c.Barra(Hueso.Objeto, Negro, new Vector3(-0.08f, 0f, 0f), new Vector3(0.08f, 0f, 0f), 0.014f);
                    for (int i = -1; i <= 1; i += 2) c.Barra(Hueso.Objeto, Negro, new Vector3(i * 0.08f, 0f, 0f), new Vector3(i * 0.1f, -0.05f, 0f), 0.012f);
                    c.Barra(Hueso.Objeto, Metal, new Vector3(0.12f, -0.04f, -0.02f), new Vector3(0.27f, 0.22f, -0.02f), 0.007f);
                    break;
                case "regadera":
                    c.Cilindro(Hueso.Objeto, Metal, new Vector3(0f, -0.15f, 0.02f), 0.085f, 0.17f, default, 10);
                    c.Barra(Hueso.Objeto, Metal, new Vector3(0f, -0.19f, 0.09f), new Vector3(0f, -0.07f, 0.3f), 0.018f);
                    c.Cono(Hueso.Objeto, Verde, new Vector3(0f, -0.06f, 0.315f), 0.018f, 0.045f, 0.05f, new Vector3(55f, 0f, 0f));
                    c.Barra(Hueso.Objeto, Verde, new Vector3(0f, -0.07f, -0.05f), new Vector3(0f, 0f, 0f), 0.012f);
                    c.Barra(Hueso.Objeto, Verde, new Vector3(0f, 0f, 0f), new Vector3(0f, -0.07f, 0.08f), 0.012f);
                    for (int i = -1; i <= 1; i++)
                    {
                        var pos = new Vector3(i * 0.36f, 0f, 0.66f - Mathf.Abs(i) * 0.1f);
                        c.Cono(Hueso.Puesto, Barro, pos + Vector3.up * 0.11f, 0.08f, 0.12f, 0.22f);
                        c.Barra(Hueso.Puesto, Verde, pos + Vector3.up * 0.2f, pos + Vector3.up * 0.42f, 0.012f);
                        c.Esfera(Hueso.Puesto, Verde, pos + Vector3.up * 0.3f, 0.07f, new Vector3(1.3f, 0.7f, 1.3f), 8);
                        c.Esfera(Hueso.Puesto, i == 0 ? Maiz : Rojo, pos + Vector3.up * 0.44f, 0.05f, null, 8);
                    }
                    break;
                case "termo":
                    c.Cilindro(Hueso.Objeto, Verde, Vector3.zero, 0.062f, 0.3f, default, 12);
                    c.Cilindro(Hueso.Objeto, Metal, new Vector3(0f, 0.175f, 0f), 0.05f, 0.05f, default, 10);
                    c.Cono(Hueso.Objeto, Negro, new Vector3(0f, 0.22f, 0f), 0.028f, 0.012f, 0.045f);
                    c.Barra(Hueso.Objeto, Negro, new Vector3(0f, 0.1f, -0.06f), new Vector3(0f, 0.08f, -0.11f), 0.012f);
                    c.Barra(Hueso.Objeto, Negro, new Vector3(0f, 0.08f, -0.11f), new Vector3(0f, -0.08f, -0.06f), 0.012f);
                    // el mate va siempre en la izquierda
                    c.Esfera(Hueso.ManoI, Madera, new Vector3(0f, -c.LMano * 0.6f, 0.055f), 0.05f, new Vector3(1f, 1.1f, 1f), 8);
                    c.Barra(Hueso.ManoI, Metal, new Vector3(0f, -c.LMano * 0.6f, 0.055f), new Vector3(0.04f, -c.LMano * 0.6f + 0.11f, 0.03f), 0.008f);
                    break;
            }
        }

        // silla de esterilla bajo el que se sienta (la cadera baja 0.45)
        static void Silla(CuerpoCivil c, float H)
        {
            float y = Cadera(c, 0.45f) * H - 0.055f * H, z = -0.03f * H;
            c.Caja(Hueso.Puesto, Claro, new Vector3(0f, y, z), new Vector3(0.44f, 0.04f, 0.38f));
            for (int i = -1; i <= 1; i += 2)
            {
                c.Barra(Hueso.Puesto, Madera, new Vector3(i * 0.19f, 0f, z + 0.16f), new Vector3(i * 0.19f, y, z + 0.16f), 0.022f);
                c.Barra(Hueso.Puesto, Madera, new Vector3(i * 0.19f, 0f, z - 0.18f), new Vector3(i * 0.19f, y + H * 0.28f, z - 0.2f), 0.022f);
            }
            c.Caja(Hueso.Puesto, Madera, new Vector3(0f, y + H * 0.24f, z - 0.2f), new Vector3(0.42f, 0.11f, 0.03f));
        }

        // altura de la cadera (fraccion del alto) con 'bajar'
        static float Cadera(CuerpoCivil c, float bajar) => (c.LPierna - (0.02f + 0.98f * bajar) * (c.LPierna - c.AltoPie)) / c.H;

        // Punto de la cabeza ya encorvada (fraccion del alto). arriba y frente en altos de cabeza, lado en fraccion del alto.
        static Vector3 EnCabeza(CuerpoCivil c, Pose p, float lado, float arriba, float frente)
        {
            var f = c.Ficha;
            float e = f.Encorvado, k = Mathf.Deg2Rad;
            float a1 = (p.inclinar * 0.5f + e * 20f) * k, a2 = 2f * a1;
            float y = Cadera(c, p.bajar) + f.Torso * 0.5f * (Mathf.Cos(a1) + Mathf.Cos(a2));
            float z = p.caderaZ + f.Torso * 0.5f * (Mathf.Sin(a1) + Mathf.Sin(a2));
            float an = a2 + (-e * 22f + p.cabezaX * 0.35f) * k;
            y += f.Cuello * Mathf.Cos(an); z += f.Cuello * Mathf.Sin(an);
            float ac = an + (-e * 10f + p.cabezaX * 0.65f) * k;
            y += f.Cabeza * (arriba * Mathf.Cos(ac) - frente * Mathf.Sin(ac));
            z += f.Cabeza * (arriba * Mathf.Sin(ac) + frente * Mathf.Cos(ac));
            return new Vector3(lado, y, z);
        }

        public override void Rutina(CuerpoCivil c, Pose p, float t)
        {
            float H = c.H;
            p.puesto = true;
            switch (c.Ficha.Rutina)
            {
                case "reprender_baston":
                    {
                        float u = Pose.Ciclo(t, 4f);
                        float k = Pose.Rampa(u, 0.12f, 0.36f) - Pose.Rampa(u, 0.74f, 0.98f);
                        float s = Pose.Onda(t, 0.8f) * k;
                        float semi = c.AnchoHombros * 0.5f / H;
                        var apoyado = new Vector3(semi + 0.07f, c.LPierna / H + 0.015f, 0.15f);
                        var alzado = new Vector3(semi + 0.05f, 0.72f + 0.05f * s, 0.27f + 0.03f * s);
                        p.Objeto(Vector3.Lerp(apoyado, alzado, k), new Vector3((-118f + 17f * s) * k, 8f * s, 0f));
                        p.agarraD = true; p.poloD = new Vector3(1f, -0.7f, -0.3f);
                        p.ManoI(-0.07f, c.LPierna / H + 0.07f, -0.08f); p.poloI = new Vector3(-1f, 0f, -0.5f);
                        p.inclinar = 9f - 13f * k; p.cabezaX = 8f - 14f * k; p.girar = -9f * s; p.cabezaY = 18f * Pose.Onda(t, 2f) * k;
                        p.puesto = false;
                        break;
                    }
                case "tejer":
                    {
                        float a = t * Mathf.PI * 2f / 0.8f;
                        float mira = Pose.Rampa(Pose.Ciclo(t, 4f), 0.62f, 0.72f) - Pose.Rampa(Pose.Ciclo(t, 4f), 0.86f, 0.96f);
                        p.Sentado(0.45f, 0.19f);
                        p.inclinar = 4f - 6f * mira; p.cabezaX = 24f - 34f * mira; p.cabezaY = 24f * mira; p.ladear = 3f * Pose.Onda(t, 2f);
                        var pos = new Vector3(0f, 0.47f + 0.035f * mira, 0.27f);
                        p.Objeto(pos, new Vector3(0f, 0f, 9f * Mathf.Sin(a)));
                        p.ManoI(-0.075f + 0.02f * Mathf.Cos(a), pos.y + 0.028f * Mathf.Sin(a), pos.z + 0.02f * Mathf.Cos(a));
                        p.ManoD(0.075f - 0.02f * Mathf.Cos(a), pos.y - 0.028f * Mathf.Sin(a), pos.z - 0.02f * Mathf.Cos(a));
                        p.poloI = new Vector3(-1f, -0.3f, -0.4f); p.poloD = new Vector3(1f, -0.3f, -0.4f);
                        break;
                    }
                case "jugar_ajedrez":
                    {
                        float u = Pose.Ciclo(t, 4f);
                        float va = Pose.Rampa(u, 0.4f, 0.52f) - Pose.Rampa(u, 0.84f, 0.96f);   // estira la mano al tablero
                        float corre = Pose.Rampa(u, 0.58f, 0.76f);                               // desliza la pieza
                        float vuelta = Pose.Rampa(u, 0.86f, 0.98f);
                        p.Sentado(0.45f, 0.19f);
                        p.inclinar = 8f + 10f * va; p.cabezaX = 16f; p.cabezaY = 14f * Pose.Onda(t, 4f) * (1f - va); p.girar = -5f * va;
                        p.Objeto(new Vector3(0f, 0.475f, 0.34f), new Vector3(0f, 0f, -90f));
                        var menton = EnCabeza(c, p, -0.015f, -0.02f, 0.55f);
                        p.ManoI(menton.x, menton.y - 0.01f * Pose.Vaiven(t, 1f), menton.z); p.poloI = new Vector3(-0.6f, -1f, 0.2f);
                        var rodilla = new Vector3(0.11f, 0.34f, 0.2f);
                        var pieza = new Vector3(Mathf.Lerp(0.07f, -0.03f, corre - vuelta), 0.55f + 0.04f * Mathf.Sin(Mathf.PI * corre), Mathf.Lerp(0.29f, 0.36f, corre - vuelta));
                        var m = Vector3.Lerp(rodilla, pieza, va);
                        p.ManoD(m.x, m.y, m.z); p.poloD = new Vector3(1f, -0.4f, -0.4f);
                        break;
                    }
                case "echar_migas":
                    {
                        // saca un puñado de la bolsa y lo abre en abanico
                        float u = Pose.Ciclo(t, 2f);
                        float tiro = Pose.Rampa(u, 0.3f, 0.62f) - Pose.Rampa(u, 0.68f, 1f);
                        float arco = Mathf.Sin(Mathf.PI * tiro);
                        p.inclinar = 6f + 9f * tiro; p.girar = -12f + 30f * tiro; p.cabezaX = 6f; p.cabezaY = -14f + 34f * tiro; p.bajar = 0.06f + 0.05f * tiro;
                        var bolsa = new Vector3(-0.05f, 0.53f, 0.3f);
                        p.objeto = true; p.objetoEnManoI = true; p.objetoPos = Vector3.zero;
                        p.ManoI(bolsa.x, bolsa.y, bolsa.z); p.poloI = new Vector3(-1f, -0.4f, -0.3f);
                        var m = Vector3.Lerp(new Vector3(0f, 0.56f, 0.31f), new Vector3(0.36f, 0.6f, 0.32f), tiro);
                        p.ManoD(m.x, m.y + 0.06f * arco, m.z + 0.08f * arco); p.poloD = new Vector3(1f, -0.6f, -0.3f);
                        break;
                    }
                case "paso_andador":
                    {
                        float u = Pose.Ciclo(t, 4f);
                        float alza = Mathf.Sin(Mathf.PI * Pose.Rampa(u, 0.02f, 0.26f));
                        float lejos = Pose.Rampa(u, 0.02f, 0.26f) - Pose.Rampa(u, 0.74f, 1f);
                        float izq = Pose.Rampa(u, 0.3f, 0.48f) - Pose.Rampa(u, 0.74f, 1f), der = Pose.Rampa(u, 0.52f, 0.7f) - Pose.Rampa(u, 0.74f, 1f);
                        p.pieI = new Vector3(0f, 0.04f * Mathf.Sin(Mathf.PI * Pose.Rampa(u, 0.3f, 0.48f)), 0.1f * izq - 0.03f);
                        p.pieD = new Vector3(0f, 0.04f * Mathf.Sin(Mathf.PI * Pose.Rampa(u, 0.52f, 0.7f)), 0.1f * der - 0.03f);
                        p.caderaZ = 0.04f * (izq + der) - 0.02f; p.bajar = 0.07f;
                        p.inclinar = 4f + 10f * lejos - 5f * (izq + der); p.cabezaX = 14f * alza - 10f * (izq * der); p.ladear = 7f * (izq - der);
                        p.Objeto(new Vector3(0f, c.LPierna / H + 0.02f + 0.07f * alza, 0.28f + 0.1f * lejos), new Vector3(-6f * alza, 0f, 0f));
                        p.agarraI = p.agarraD = true; p.puesto = false;
                        break;
                    }
                case "sintonizar_radio":
                    {
                        float u = Pose.Ciclo(t, 4f);
                        float oreja = Pose.Rampa(u, 0.4f, 0.62f) - Pose.Rampa(u, 0.74f, 1f);
                        float a = t * Mathf.PI * 2f / 0.8f;
                        p.inclinar = 3f; p.cabezaX = 18f * (1f - oreja); p.ladear = 10f * oreja; p.cabezaY = -16f * oreja;
                        p.girar = 5f * Pose.Onda(t, 1f) * oreja; p.bajar = 0.03f + 0.025f * Pose.Vaiven(t, 1f) * oreja;
                        var oido = EnCabeza(c, p, 0.2f, 0.5f, 0.3f);
                        var pos = Vector3.Lerp(new Vector3(0.02f, 0.7f, 0.25f), new Vector3(oido.x, oido.y + 0.13f / H, oido.z + 0.02f), oreja);
                        var giro = Quaternion.Euler(0f, -35f * oreja, 0f);
                        p.Objeto(pos, giro.eulerAngles);
                        var base_ = pos + giro * new Vector3(0.06f, -0.23f, 0f) / H;
                        p.ManoD(base_.x, base_.y, base_.z); p.poloD = new Vector3(1f, -1f, 0f);
                        // la izquierda gira el dial y despues queda marcando el compas sobre el muslo
                        var dial = pos + new Vector3(0.08f + 0.028f * Mathf.Cos(a), -0.11f + 0.028f * Mathf.Sin(a), 0.085f) / H;
                        var muslo = new Vector3(-0.16f, 0.5f + 0.035f * Pose.Vaiven(t, 0.5f), 0.17f);
                        var m = Vector3.Lerp(dial, muslo, oreja);
                        p.ManoI(m.x, m.y, m.z); p.poloI = new Vector3(-1f, -0.7f, 0f);
                        p.puesto = false;
                        break;
                    }
                case "regar_macetas":
                    {
                        // tres macetas, con una pausa volcando agua en cada una
                        float k = Pose.Ciclo(t, 4f) * 4f; int i = Mathf.Min(3, (int)k); float u = Pose.Rampa(k - i, 0.45f, 1f);
                        float X(int n) => n % 4 == 0 ? -0.14f : n % 4 == 2 ? 0.2f : 0.03f;
                        float x = Mathf.Lerp(X(i), X(i + 1), u);
                        float vuelca = 1f - Mathf.Sin(Mathf.PI * u);
                        p.inclinar = 17f + 7f * vuelca; p.girar = 90f * x; p.cabezaX = 14f; p.cabezaY = 40f * x; p.bajar = 0.07f;
                        p.pieI.z = 0.05f; p.pieD.z = -0.05f;
                        p.ManoD(x + 0.03f, 0.56f - 0.02f * vuelca, 0.25f); p.poloD = new Vector3(1f, -0.3f, -0.6f);
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero; p.objetoGiro = new Vector3(4f + 30f * vuelca, 45f * x, 0f);
                        p.ManoI(-0.14f, c.LPierna / H + 0.04f, -0.02f); p.poloI = new Vector3(-1f, 0f, -0.4f);
                        break;
                    }
                case "ronda_mate_termo":
                    {
                        float u = Pose.Ciclo(t, 4f);
                        float ceba = Pose.Rampa(u, 0f, 0.18f) - Pose.Rampa(u, 0.32f, 0.56f);
                        float toma = Pose.Rampa(u, 0.54f, 0.72f) - Pose.Rampa(u, 0.82f, 1f);
                        p.inclinar = 4f * ceba - 8f * toma; p.cabezaX = 20f * ceba - 8f * toma; p.girar = -8f * ceba; p.cabezaY = 20f * Pose.Onda(t, 4f) * (1f - ceba) * (1f - toma);
                        var boca = EnCabeza(c, p, -0.012f, 0.2f, 0.75f);
                        var panza = new Vector3(-0.07f, 0.64f, 0.26f);
                        var mate = Vector3.Lerp(panza, boca + new Vector3(0f, -0.02f, 0f), toma);
                        p.ManoI(mate.x, mate.y, mate.z); p.poloI = new Vector3(-1f, -1f, 0f);
                        float semi = c.AnchoHombros * 0.5f / H;
                        var guardado = new Vector3(semi + 0.035f, c.LPierna / H + 0.13f, 0.03f);
                        var vierte = new Vector3(0.1f, 0.74f, 0.27f);
                        var pos = Vector3.Lerp(guardado, vierte, ceba);
                        var giro = Quaternion.Slerp(Quaternion.identity, Quaternion.Euler(0f, 0f, 75f), ceba);
                        p.Objeto(pos, giro.eulerAngles);
                        var asa = pos + giro * new Vector3(0f, 0f, -0.09f) / H;
                        p.ManoD(asa.x, asa.y, asa.z); p.poloD = new Vector3(1f, -0.5f, -0.5f);
                        p.puesto = false;
                        break;
                    }
            }
        }
    }
}
