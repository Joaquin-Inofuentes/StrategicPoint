using UnityEngine;

namespace SP.Vida.Gente
{
    // Ninos y adolescentes: cada uno con su juego.
    [FamiliaVida("ninos", "civiles")]
    public sealed class Familia_Ninos : FamiliaCivil
    {
        static readonly Color Metal = new Color(0.62f, 0.65f, 0.7f), Negro = new Color(0.08f, 0.08f, 0.09f), Blanco = new Color(0.94f, 0.94f, 0.92f),
            Rojo = new Color(0.85f, 0.14f, 0.1f), Azul = new Color(0.12f, 0.35f, 0.8f), Amarillo = new Color(0.97f, 0.78f, 0.1f),
            Madera = new Color(0.55f, 0.36f, 0.18f), Celeste = new Color(0.65f, 0.9f, 1f);

        // radio del aro de Sofi, en fraccion del alto
        const float RadioAro = 0.185f;

        public override void Vestir(CuerpoCivil c)
        {
            float H = c.H;
            switch (c.Ficha.Objeto)
            {
                case "avioncito":
                    // origen = panza del avion; nariz hacia +Z
                    c.Capsula(Hueso.Objeto, Rojo, new Vector3(0f, 0.05f, 0f), 0.04f, 0.3f, new Vector3(90f, 0f, 0f));
                    c.Caja(Hueso.Objeto, Blanco, new Vector3(0f, 0.055f, 0.02f), new Vector3(0.38f, 0.016f, 0.08f), default, 0.006f);
                    c.Caja(Hueso.Objeto, Blanco, new Vector3(0f, 0.06f, -0.12f), new Vector3(0.15f, 0.012f, 0.045f));
                    c.Caja(Hueso.Objeto, Azul, new Vector3(0f, 0.11f, -0.125f), new Vector3(0.014f, 0.09f, 0.05f));
                    c.Caja(Hueso.Objeto, Negro, new Vector3(0f, 0.05f, 0.165f), new Vector3(0.13f, 0.018f, 0.01f));
                    c.Caja(Hueso.Objeto, Negro, new Vector3(0f, 0f, 0f), new Vector3(0.025f, 0.05f, 0.025f));
                    // pista dibujada con tiza y un hangar de carton
                    for (int i = 0; i < 4; i++) c.Caja(Hueso.Puesto, Blanco, new Vector3(0.42f, 0.004f, -0.3f + i * 0.22f), new Vector3(0.05f, 0.006f, 0.12f));
                    c.Caja(Hueso.Puesto, Madera, new Vector3(-0.48f, 0.12f, 0.3f), new Vector3(0.26f, 0.24f, 0.26f));
                    c.Caja(Hueso.Puesto, Negro, new Vector3(-0.48f, 0.09f, 0.165f), new Vector3(0.16f, 0.17f, 0.01f));
                    break;
                case "cometa":
                    {
                        // origen = carretel entre las manos; el hilo y la cometa van con el, asi se mece con los tirones
                        c.Cilindro(Hueso.Objeto, Madera, Vector3.zero, 0.022f, 0.2f, new Vector3(0f, 0f, 90f));
                        c.Cilindro(Hueso.Objeto, Blanco, Vector3.zero, 0.036f, 0.07f, new Vector3(0f, 0f, 90f));
                        var k = new Vector3(0f, 0.93f, 0.42f);
                        c.Barra(Hueso.Objeto, Blanco, Vector3.zero, k, 0.004f, 4);
                        for (int i = -1; i <= 1; i += 2)
                        {
                            // rombo: dos mitades de dos colores
                            c.Caja(Hueso.Objeto, i < 0 ? Rojo : Amarillo, k + new Vector3(i * 0.075f, 0.04f, 0f), new Vector3(0.17f, 0.17f, 0.012f), new Vector3(0f, 0f, 45f));
                        }
                        c.Caja(Hueso.Objeto, Azul, k + new Vector3(0f, 0.15f, 0f), new Vector3(0.12f, 0.12f, 0.016f), new Vector3(0f, 0f, 45f));
                        c.Caja(Hueso.Objeto, Azul, k + new Vector3(0f, -0.07f, 0f), new Vector3(0.12f, 0.12f, 0.016f), new Vector3(0f, 0f, 45f));
                        var a = k + new Vector3(0f, -0.15f, 0f);
                        for (int i = 0; i < 3; i++)
                        {
                            var b = a + new Vector3(i % 2 == 0 ? 0.1f : -0.1f, -0.11f, -0.02f);
                            c.Barra(Hueso.Objeto, Blanco, a, b, 0.004f, 4);
                            c.Caja(Hueso.Objeto, i == 1 ? Amarillo : Rojo, b, new Vector3(0.07f, 0.03f, 0.012f), new Vector3(0f, 0f, 20f));
                            a = b;
                        }
                        c.AgarreI = new Vector3(-0.085f, 0f, 0f); c.AgarreD = new Vector3(0.085f, 0f, 0f);
                        break;
                    }
                case "soga_saltar":
                    {
                        // origen = centro entre las manos; el arco cuelga hacia -Y y gira sobre el eje X
                        float x = 0.17f * H, r = 0.5f * H, z = -0.05f * H;
                        var antes = new Vector3(-x, 0f, z);
                        for (int i = 1; i <= 12; i++)
                        {
                            float a = Mathf.PI * i / 12f;
                            var ahora = new Vector3(-x * Mathf.Cos(a), -r * Mathf.Pow(Mathf.Sin(a), 0.6f), z);
                            if (i == 12) ahora = new Vector3(x, 0f, z);
                            c.Barra(Hueso.Objeto, Amarillo, antes, ahora, 0.011f);
                            antes = ahora;
                        }
                        for (int i = -1; i <= 1; i += 2) c.Cilindro(Hueso.Objeto, Rojo, new Vector3(i * x, 0f, z), 0.022f, 0.11f, new Vector3(0f, 0f, 90f));
                        c.AgarreI = new Vector3(-x, 0f, z); c.AgarreD = new Vector3(x, 0f, z);
                        break;
                    }
                case "triciclo":
                    {
                        // origen = centro del manubrio; el piso queda a LPierna + 0.02 H por debajo
                        float piso = -(c.LPierna + 0.02f * H);
                        var eje = new Vector3(0f, piso + 0.07f, 0.08f);
                        c.Barra(Hueso.Objeto, Metal, new Vector3(-0.13f, 0f, 0f), new Vector3(0.13f, 0f, 0f), 0.014f);
                        for (int i = -1; i <= 1; i += 2)
                        {
                            c.Cilindro(Hueso.Objeto, Azul, new Vector3(i * 0.13f, 0f, 0f), 0.022f, 0.06f, new Vector3(0f, 0f, 90f));
                            c.Barra(Hueso.Objeto, Rojo, new Vector3(i * 0.035f, 0f, 0f), eje + new Vector3(i * 0.035f, 0f, 0f), 0.013f);
                            var rueda = new Vector3(i * 0.15f, piso + 0.072f, -0.27f);
                            c.Cilindro(Hueso.Objeto, Negro, rueda, 0.072f, 0.04f, new Vector3(0f, 0f, 90f), 14);
                            c.Cilindro(Hueso.Objeto, Amarillo, rueda, 0.03f, 0.046f, new Vector3(0f, 0f, 90f));
                            c.Caja(Hueso.Objeto, Negro, eje + new Vector3(i * 0.075f, 0f, 0f), new Vector3(0.06f, 0.02f, 0.035f));
                        }
                        c.Cilindro(Hueso.Objeto, Negro, eje, 0.07f, 0.045f, new Vector3(0f, 0f, 90f), 16);
                        c.Cilindro(Hueso.Objeto, Amarillo, eje, 0.028f, 0.055f, new Vector3(0f, 0f, 90f));
                        var asiento = new Vector3(0f, piso + 0.26f, -0.2f);
                        c.Barra(Hueso.Objeto, Rojo, eje + new Vector3(0f, 0.16f, -0.03f), asiento, 0.022f);
                        c.Barra(Hueso.Objeto, Rojo, asiento, new Vector3(0f, piso + 0.072f, -0.27f), 0.02f);
                        c.Barra(Hueso.Objeto, Metal, new Vector3(-0.15f, piso + 0.072f, -0.27f), new Vector3(0.15f, piso + 0.072f, -0.27f), 0.012f);
                        c.Caja(Hueso.Objeto, Azul, asiento + new Vector3(0f, 0.015f, 0f), new Vector3(0.14f, 0.035f, 0.13f), default, 0.012f);
                        c.AgarreI = new Vector3(-0.12f, 0f, 0f); c.AgarreD = new Vector3(0.12f, 0f, 0f);
                        for (int i = 0; i < 3; i++) c.Cono(Hueso.Puesto, new Color(1f, 0.45f, 0.05f), new Vector3(i % 2 == 0 ? -0.42f : -0.34f, 0.08f, -0.35f + i * 0.35f), 0.06f, 0.01f, 0.16f);
                        break;
                    }
                case "pelota":
                    c.Esfera(Hueso.Objeto, Blanco, Vector3.zero, 0.105f, null, 14);
                    for (int i = 0; i < 6; i++)
                    {
                        var d = i < 2 ? Vector3.right : i < 4 ? Vector3.up : Vector3.forward;
                        if (i % 2 == 1) d = -d;
                        c.Cilindro(Hueso.Objeto, Negro, d * 0.098f, 0.034f, 0.018f, Quaternion.FromToRotation(Vector3.up, d).eulerAngles, 5);
                    }
                    // arco armado con dos mochilas
                    for (int i = -1; i <= 1; i += 2) c.Caja(Hueso.Puesto, i < 0 ? Rojo : Azul, new Vector3(i * 0.55f, 0.11f, 0.6f), new Vector3(0.2f, 0.22f, 0.13f), default, 0.04f);
                    break;
                case "burbujero":
                    c.Cilindro(Hueso.Objeto, Rojo, new Vector3(0f, 0.065f, 0f), 0.012f, 0.19f);
                    c.Aro(Hueso.Objeto, Amarillo, new Vector3(0f, 0.2f, 0f), 0.045f, 0.01f, new Vector3(90f, 0f, 0f));
                    // tarro de jabon y pompas en el aire
                    c.Cilindro(Hueso.Puesto, Azul, new Vector3(-0.3f, 0.07f, 0.15f), 0.07f, 0.14f, default, 10);
                    c.Cilindro(Hueso.Puesto, Blanco, new Vector3(-0.3f, 0.15f, 0.15f), 0.055f, 0.025f, default, 10);
                    for (int i = 0; i < 7; i++)
                    {
                        float x = i == 0 ? 0.04f : i == 1 ? -0.14f : i == 2 ? 0.22f : i == 3 ? -0.03f : i == 4 ? 0.34f : i == 5 ? -0.31f : 0.13f;
                        float y = i == 0 ? 0.82f : i == 1 ? 0.98f : i == 2 ? 1.06f : i == 3 ? 1.18f : i == 4 ? 0.86f : i == 5 ? 0.9f : 1.3f;
                        c.Esfera(Hueso.Puesto, Celeste, new Vector3(x, y * H, 0.3f + (i % 3) * 0.13f), 0.028f + (i % 3) * 0.012f, null, 8);
                    }
                    break;
                case "patineta":
                    // origen = centro de la tabla; el largo va en Z
                    c.Caja(Hueso.Objeto, c.Detalle, Vector3.zero, new Vector3(0.21f, 0.026f, 0.66f), default, 0.01f);
                    c.Caja(Hueso.Objeto, Negro, new Vector3(0f, 0.015f, 0f), new Vector3(0.19f, 0.006f, 0.56f));
                    for (int i = -1; i <= 1; i += 2)
                    {
                        c.Caja(Hueso.Objeto, c.Detalle, new Vector3(0f, 0.022f, i * 0.36f), new Vector3(0.18f, 0.022f, 0.1f), new Vector3(-i * 22f, 0f, 0f), 0.008f);
                        c.Caja(Hueso.Objeto, Metal, new Vector3(0f, -0.025f, i * 0.22f), new Vector3(0.14f, 0.025f, 0.045f));
                        for (int j = -1; j <= 1; j += 2) c.Cilindro(Hueso.Objeto, Amarillo, new Vector3(j * 0.085f, -0.042f, i * 0.22f), 0.032f, 0.04f, new Vector3(0f, 0f, 90f));
                    }
                    // cajon para saltar
                    c.Caja(Hueso.Puesto, Madera, new Vector3(-0.75f, 0.09f, 0f), new Vector3(0.22f, 0.18f, 0.42f));
                    c.Caja(Hueso.Puesto, Metal, new Vector3(-0.65f, 0.19f, 0f), new Vector3(0.025f, 0.025f, 0.44f));
                    break;
                case "aro":
                    {
                        // origen = un punto del aro; el centro cuelga hacia -Y y el aro esta en el plano YZ
                        float r = RadioAro * H;
                        var antes = new Vector3(0f, 0f, 0f);
                        for (int i = 1; i <= 20; i++)
                        {
                            float a = Mathf.PI * 2f * i / 20f;
                            var ahora = new Vector3(0f, -r + r * Mathf.Cos(a), r * Mathf.Sin(a));
                            c.Barra(Hueso.Objeto, i % 4 < 2 ? c.Detalle : Amarillo, antes, ahora, 0.019f);
                            antes = ahora;
                        }
                        break;
                    }
            }
        }

        public override void Rutina(CuerpoCivil c, Pose p, float t)
        {
            float H = c.H;
            p.puesto = true;
            switch (c.Ficha.Rutina)
            {
                case "volar_avioncito":
                    {
                        // el avion hace un ocho por encima de la cabeza y el chico lo sigue con todo el cuerpo
                        float s = Pose.Onda(t, 4f), o = Pose.Onda(t, 2f), k = Mathf.Cos(t * Mathf.PI * 0.5f);
                        p.girar = 30f * s; p.cabezaY = 16f * s; p.cabezaX = -16f - 8f * o; p.ladear = -12f * s; p.inclinar = 4f + 5f * o;
                        var pos = new Vector3(0.25f + 0.14f * s, 0.9f + 0.13f * o, 0.23f + 0.05f * k);
                        p.ManoD(pos.x, pos.y, pos.z); p.poloD = new Vector3(1f, -0.6f, 0f);
                        p.Objeto(pos + new Vector3(0f, 0.03f, 0f), new Vector3(-22f * Pose.Onda(t, 2f, 0.25f), 35f * k, -30f * k));
                        // el otro brazo hace de ala
                        p.abrirI = 82f + 22f * s; p.adelanteI = -10f * o; p.codoI = 10f;
                        p.pieI = new Vector3(0f, 0.06f * Mathf.Max(0f, Pose.Onda(t, 1f)), 0.07f * o);
                        p.pieD = new Vector3(0f, 0.06f * Mathf.Max(0f, -Pose.Onda(t, 1f)), -0.07f * o);
                        p.caderaX = 0.04f * s; p.bajar = 0.08f;
                        break;
                    }
                case "remontar_cometa":
                    {
                        // dos tirones cortos y uno largo, retrocediendo
                        float tir = Pose.Vaiven(t, 1.333333f), mec = Pose.Onda(t, 4f);
                        tir *= tir;
                        p.inclinar = -5f - 11f * tir; p.cabezaX = -24f + 7f * tir; p.cabezaY = 14f * mec; p.girar = 9f * mec;
                        p.pieI = new Vector3(0f, 0f, 0.09f); p.pieD = new Vector3(0f, 0.04f * tir, -0.09f); p.bajar = 0.06f + 0.08f * tir; p.caderaZ = -0.04f * tir;
                        p.Objeto(new Vector3(0.05f * mec, 0.6f + 0.05f * tir, 0.24f - 0.11f * tir), new Vector3(-9f * tir, 0f, -14f * mec));
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-1f, -0.6f, -0.3f); p.poloD = new Vector3(1f, -0.6f, -0.3f);
                        break;
                    }
                case "saltar_soga":
                    {
                        // una vuelta cada 0.8 s, pasando de un pie al otro: se levanta el que deja pasar la soga
                        float giro = Pose.Ciclo(t, 0.8f) * 360f;
                        float paso = Mathf.Cos(t * Mathf.PI / 0.8f);
                        float upI = paso > 0f ? paso * paso : 0f, upD = paso < 0f ? paso * paso : 0f;
                        float rebote = Pose.Vaiven(t, 0.8f);
                        p.puesto = false;
                        p.bajar = 0.03f + 0.09f * (1f - rebote); p.caderaX = 0.025f * (upD - upI);
                        p.pieI = new Vector3(0.01f, 0.11f * upI, -0.04f * upI); p.pieD = new Vector3(-0.01f, 0.11f * upD, -0.04f * upD);
                        p.inclinar = 5f * rebote; p.ladear = 7f * (upD - upI); p.cabezaX = 9f * Pose.Onda(t, 0.8f); p.cabezaY = 8f * Pose.Onda(t, 4f);
                        p.Objeto(new Vector3(0f, 0.5f + 0.012f * Pose.Onda(t, 0.8f, 0.25f), 0.12f), new Vector3(giro, 0f, 0f));
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-0.5f, 0f, -1f); p.poloD = new Vector3(0.5f, 0f, -1f);
                        break;
                    }
                case "pedalear_triciclo":
                    {
                        float a = t * Mathf.PI * 2f, v = Pose.Onda(t, 4f);
                        float piso = c.LPierna + 0.02f * H;
                        float avance = 0.05f * v;
                        p.bajar = 0.34f; p.caderaZ = avance;
                        p.inclinar = 13f + 6f * Pose.Onda(t, 0.5f); p.ladear = 7f * Mathf.Sin(a); p.cabezaX = -6f; p.cabezaY = 18f * Pose.Onda(t, 2f);
                        // pies en los pedales del eje delantero, en contrafase
                        float py = 0.027f / H, pz = 0.27f / H, rad = 0.027f / H, largo = 0.05f / H;
                        p.pieI = new Vector3(-0.02f, py + rad * Mathf.Sin(a), avance + pz + largo * Mathf.Cos(a));
                        p.pieD = new Vector3(0.02f, py - rad * Mathf.Sin(a), avance + pz - largo * Mathf.Cos(a));
                        p.Objeto(new Vector3(0f, piso / H, avance + 0.2f / H), Vector3.zero);
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-1f, -0.5f, -0.3f); p.poloD = new Vector3(1f, -0.5f, -0.3f);
                        break;
                    }
                case "jueguito":
                    {
                        // toques alternados: derecha e izquierda, la pelota sube entre uno y otro
                        float u = Pose.Ciclo(t, 2f);
                        float toqueD = Mathf.Pow(Mathf.Max(0f, Mathf.Cos(u * Mathf.PI * 2f)), 3f), toqueI = Mathf.Pow(Mathf.Max(0f, -Mathf.Cos(u * Mathf.PI * 2f)), 3f);
                        float v = Mathf.Repeat(u * 2f, 1f), sube = 4f * v * (1f - v);
                        float lado = 0.09f * Mathf.Cos(u * Mathf.PI * 2f);
                        p.pieD = new Vector3(-0.02f * toqueD, 0.15f * toqueD, 0.17f * toqueD);
                        p.pieI = new Vector3(0.02f * toqueI, 0.15f * toqueI, 0.17f * toqueI);
                        p.bajar = 0.07f; p.inclinar = 9f; p.ladear = 8f * Mathf.Cos(u * Mathf.PI * 2f);
                        p.cabezaX = 26f - 30f * sube; p.cabezaY = 9f * Mathf.Cos(u * Mathf.PI * 2f);
                        p.abrirI = 48f + 16f * toqueD; p.abrirD = 48f + 16f * toqueI; p.codoI = p.codoD = 28f;
                        p.Objeto(new Vector3(lado, 0.24f + 0.34f * sube, 0.24f), new Vector3(sube * 70f, lado * 300f, 0f));
                        break;
                    }
                case "soplar_burbujas":
                    {
                        // 0..2 s sopla por el aro; 2..4 s barre el aire con el burbujero
                        float u = Pose.Ciclo(t, 4f) * 4f;
                        float brazo = Pose.Rampa(u, 1.3f, 2.5f) - Pose.Rampa(u, 2.8f, 4f);
                        float boca = (c.AltoHombro + c.LCuello + c.HCabeza * 0.3f) / H;
                        var aBoca = new Vector3(0.015f, boca - 0.2f / H, c.HCabeza * 0.5f / H + 0.11f);
                        float barrido = Pose.Onda(t, 1f);
                        var aire = new Vector3(0.24f + 0.09f * barrido, 0.77f + 0.05f * Pose.Onda(t, 0.5f), 0.22f);
                        var mano = Vector3.Lerp(aBoca, aire, brazo);
                        p.ManoD(mano.x, mano.y, mano.z); p.poloD = new Vector3(1f, -0.4f, -0.3f);
                        p.Objeto(mano, new Vector3(0f, 0f, -25f * brazo * barrido));
                        p.inclinar = 8f * (1f - brazo) - 3f * brazo; p.cabezaX = 6f * (1f - brazo) - 14f * brazo; p.cabezaY = 24f * brazo;
                        p.girar = 16f * brazo; p.ladear = 4f * Pose.Onda(t, 2f);
                        p.abrirI = 18f + 30f * brazo; p.adelanteI = 12f; p.codoI = 40f;
                        p.bajar = 0.04f + 0.05f * Pose.Vaiven(t, 2f);
                        break;
                    }
                case "impulsar_patineta":
                    {
                        // pie derecho arriba de la tabla; el izquierdo empuja contra el piso cada 2 s y vuelve rozando
                        float u = Pose.Ciclo(t, 2f);
                        float empuje = u < 0.55f ? Pose.Rampa(u, 0f, 0.55f) : 1f - Pose.Rampa(u, 0.55f, 1f);
                        float fuerza = Mathf.Sin(Mathf.Clamp01(u / 0.55f) * Mathf.PI);
                        float v = Pose.Onda(t, 4f);
                        float x = 0.05f * v;
                        p.caderaX = x * 0.6f;
                        p.bajar = 0.13f + 0.14f * fuerza;
                        p.pieD = new Vector3(x, 0.072f / H, 0.04f);
                        p.pieI = new Vector3(-0.07f, 0f, 0.14f - 0.34f * empuje);
                        p.inclinar = 12f + 14f * fuerza; p.girar = 16f * v; p.cabezaY = 14f * Pose.Onda(t, 4f, 0.25f); p.cabezaX = -8f;
                        p.abrirI = 24f + 14f * fuerza; p.abrirD = 30f + 16f * Mathf.Abs(v);
                        p.adelanteI = -30f + 65f * empuje; p.adelanteD = 30f - 55f * empuje; p.codoI = p.codoD = 30f;
                        p.Objeto(new Vector3(x + 0.02f, 0.072f / H - 0.012f, 0.04f), new Vector3(0f, 8f * v, 6f * v));
                        break;
                    }
                case "girar_aro":
                    {
                        float a = t * Mathf.PI * 2f / 1.0f, s = Mathf.Sin(a), k = Mathf.Cos(a);
                        p.caderaX = -0.04f * k; p.caderaZ = -0.04f * s; p.caderaGiro = 10f * s;
                        p.ladear = 9f * k; p.inclinar = 7f * s; p.cabezaY = 10f * Pose.Onda(t, 4f); p.cabezaX = -4f;
                        p.bajar = 0.07f + 0.03f * Pose.Onda(t, 0.5f);
                        p.pieI.x = -0.05f; p.pieD.x = 0.05f;
                        // brazos en alto, fuera del recorrido del aro
                        p.abrirI = 118f + 18f * Pose.Onda(t, 4f); p.abrirD = 118f - 18f * Pose.Onda(t, 4f); p.codoI = p.codoD = 30f + 10f * k;
                        float cintura = (c.AltoCadera + 0.08f * H) / H;
                        var centro = new Vector3(0.075f * k, cintura + 0.012f * s, 0.075f * s);
                        var giro = Quaternion.Euler(7f * s, 0f, -90f + 7f * k);
                        p.Objeto(centro - giro * new Vector3(0f, -RadioAro, 0f), giro.eulerAngles);
                        break;
                    }
            }
        }
    }
}
