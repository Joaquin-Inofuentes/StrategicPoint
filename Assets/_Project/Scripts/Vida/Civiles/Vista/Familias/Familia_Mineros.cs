using UnityEngine;

namespace SP.Vida.Gente
{
    // Mineros y salineros.
    [FamiliaVida("mineros", "civiles")]
    public sealed class Familia_Mineros : FamiliaCivil
    {
        static readonly Color Metal = new Color(0.5f, 0.53f, 0.58f), Negro = new Color(0.08f, 0.08f, 0.09f), Madera = new Color(0.5f, 0.33f, 0.18f),
            Roca = new Color(0.34f, 0.31f, 0.3f), Veta = new Color(0.9f, 0.7f, 0.2f), Sal = new Color(0.95f, 0.95f, 0.97f), SalRosa = new Color(0.93f, 0.72f, 0.7f),
            Arpillera = new Color(0.72f, 0.6f, 0.38f), Oxido = new Color(0.55f, 0.27f, 0.12f), Fuego = new Color(1f, 0.75f, 0.25f);

        public override void Vestir(CuerpoCivil c)
        {
            float H = c.H;
            switch (c.Ficha.Objeto)
            {
                case "pico":
                    c.Cilindro(Hueso.Objeto, Madera, new Vector3(0f, 0.19f, 0f), 0.024f, 0.74f);
                    c.Caja(Hueso.Objeto, Metal, new Vector3(0f, 0.54f, 0f), new Vector3(0.06f, 0.07f, 0.12f), default, 0.01f);
                    c.Cono(Hueso.Objeto, Metal, new Vector3(0f, 0.525f, 0.16f), 0.032f, 0.006f, 0.22f, new Vector3(97f, 0f, 0f), 8);
                    c.Cono(Hueso.Objeto, Metal, new Vector3(0f, 0.525f, -0.16f), 0.032f, 0.006f, 0.22f, new Vector3(-97f, 0f, 0f), 8);
                    c.AgarreD = new Vector3(0f, -0.14f, 0f); c.AgarreI = new Vector3(0f, 0.08f, 0f);
                    // frente de roca con veta: corrido a la izquierda para que se vea donde clava el pico
                    c.Caja(Hueso.Puesto, Roca, new Vector3(-0.3f, 0.3f, 1.02f), new Vector3(0.56f, 0.6f, 0.3f), new Vector3(0f, 6f, 4f), 0.09f);
                    c.Caja(Hueso.Puesto, Roca * 0.82f, new Vector3(-0.27f, 0.76f, 1.05f), new Vector3(0.46f, 0.4f, 0.24f), new Vector3(0f, -8f, -7f), 0.08f);
                    c.Caja(Hueso.Puesto, Roca * 1.18f, new Vector3(-0.66f, 0.12f, 0.9f), new Vector3(0.22f, 0.24f, 0.2f), new Vector3(10f, 30f, 12f), 0.05f);
                    c.Barra(Hueso.Puesto, Veta, new Vector3(-0.52f, 0.2f, 1.19f), new Vector3(-0.28f, 0.52f, 1.19f), 0.03f);
                    c.Barra(Hueso.Puesto, Veta, new Vector3(-0.28f, 0.52f, 1.19f), new Vector3(-0.1f, 0.84f, 1.19f), 0.028f);
                    for (int i = 0; i < 3; i++) c.Esfera(Hueso.Puesto, Veta, new Vector3(-0.01f, 0.24f + i * 0.27f, 0.98f + (i % 2) * 0.12f), 0.045f, null, 6);
                    break;
                case "vagoneta":
                    {
                        // origen = barra de empuje; las ruedas apoyan en el piso
                        float piso = -(c.LPierna + 0.02f * H);
                        c.Barra(Hueso.Objeto, Madera, new Vector3(-0.27f, 0f, 0f), new Vector3(0.27f, 0f, 0f), 0.022f);
                        for (int i = -1; i <= 1; i += 2)
                        {
                            c.Barra(Hueso.Objeto, Metal, new Vector3(i * 0.24f, 0f, 0f), new Vector3(i * 0.24f, -0.12f, 0.15f), 0.018f);
                            c.Caja(Hueso.Objeto, Oxido, new Vector3(i * 0.29f, -0.18f, 0.47f), new Vector3(0.04f, 0.34f, 0.62f), new Vector3(0f, 0f, -i * 10f));
                            for (int j = 0; j < 2; j++)
                            {
                                c.Cilindro(Hueso.Objeto, Negro, new Vector3(i * 0.27f, piso + 0.095f, 0.27f + j * 0.4f), 0.095f, 0.05f, new Vector3(0f, 0f, 90f), 12);
                                c.Barra(Hueso.Objeto, Negro, new Vector3(i * 0.22f, piso + 0.1f, 0.27f + j * 0.4f), new Vector3(i * 0.22f, -0.34f, 0.27f + j * 0.4f), 0.02f);
                            }
                            c.Barra(Hueso.Puesto, Metal, new Vector3(i * 0.27f, 0.012f, -0.1f), new Vector3(i * 0.27f, 0.012f, 1.5f), 0.012f);
                        }
                        c.Caja(Hueso.Objeto, Oxido * 0.8f, new Vector3(0f, -0.35f, 0.47f), new Vector3(0.5f, 0.04f, 0.6f));
                        c.Caja(Hueso.Objeto, Oxido, new Vector3(0f, -0.18f, 0.16f), new Vector3(0.54f, 0.34f, 0.04f));
                        c.Caja(Hueso.Objeto, Oxido, new Vector3(0f, -0.18f, 0.79f), new Vector3(0.54f, 0.34f, 0.04f));
                        for (int i = 0; i < 6; i++)
                            c.Esfera(Hueso.Objeto, i % 3 == 0 ? Veta : Roca, new Vector3(-0.14f + (i % 3) * 0.14f, -0.04f + (i % 2) * 0.03f, 0.33f + (i / 3) * 0.26f), 0.12f, null, 7);
                        c.AgarreI = new Vector3(-0.18f, 0f, 0f); c.AgarreD = new Vector3(0.18f, 0f, 0f);
                        for (int j = 0; j < 5; j++) c.Caja(Hueso.Puesto, Madera, new Vector3(0f, 0.005f, j * 0.36f), new Vector3(0.72f, 0.01f, 0.08f));
                        break;
                    }
                case "rastrillo":
                    {
                        float largo = (c.Ficha.Pierna + 0.1f) * H;
                        c.Barra(Hueso.Objeto, Madera, new Vector3(0f, -largo + 0.03f, 0f), new Vector3(0f, 0.4f, 0f), 0.02f);
                        c.Caja(Hueso.Objeto, Madera * 0.8f, new Vector3(0f, -largo + 0.06f, 0f), new Vector3(0.62f, 0.06f, 0.07f), default, 0.01f);
                        for (int i = 0; i < 7; i++) c.Caja(Hueso.Objeto, Madera * 0.8f, new Vector3(-0.27f + i * 0.09f, -largo + 0.015f, 0f), new Vector3(0.025f, 0.05f, 0.04f));
                        c.AgarreD = Vector3.zero; c.AgarreI = new Vector3(0f, 0.27f, 0f);
                        // parvas de sal junto a la pileta
                        c.Cono(Hueso.Puesto, Sal, new Vector3(-0.75f, 0.17f, 0.95f), 0.3f, 0.02f, 0.34f);
                        c.Cono(Hueso.Puesto, Sal, new Vector3(-0.8f, 0.12f, 0.3f), 0.22f, 0.02f, 0.24f);
                        c.Caja(Hueso.Puesto, Sal * 0.92f, new Vector3(0f, 0.004f, 0.95f), new Vector3(0.9f, 0.008f, 0.8f));
                        break;
                    }
                case "bolsa_sal":
                    c.Caja(Hueso.Objeto, Arpillera, new Vector3(0f, -0.04f, 0f), new Vector3(0.24f, 0.32f, 0.26f), default, 0.08f);
                    c.Cono(Hueso.Objeto, Arpillera * 0.85f, new Vector3(0f, 0.14f, 0f), 0.085f, 0.04f, 0.07f);
                    c.Cono(Hueso.Objeto, Arpillera, new Vector3(0f, 0.2f, 0f), 0.03f, 0.065f, 0.05f);
                    c.Esfera(Hueso.Objeto, Sal, new Vector3(0f, 0.225f, 0f), 0.04f, new Vector3(1f, 0.6f, 1f), 8);
                    c.Caja(Hueso.Objeto, c.Detalle, new Vector3(0f, -0.04f, 0f), new Vector3(0.248f, 0.08f, 0.268f), default, 0.02f);
                    c.AgarreI = new Vector3(-0.13f, 0.06f, 0f); c.AgarreD = new Vector3(0.13f, 0.06f, 0f);
                    // mesa de embolsado con la parva y bolsas llenas
                    c.Caja(Hueso.Puesto, Madera, new Vector3(-0.05f, H * 0.37f, 0.48f), new Vector3(0.7f, 0.05f, 0.4f));
                    for (int i = -1; i <= 1; i += 2) c.Caja(Hueso.Puesto, Madera * 0.8f, new Vector3(-0.05f + i * 0.31f, H * 0.18f, 0.48f), new Vector3(0.05f, H * 0.36f, 0.34f));
                    c.Cono(Hueso.Puesto, Sal, new Vector3(-0.27f, H * 0.37f + 0.09f, 0.5f), 0.14f, 0.01f, 0.14f);
                    for (int i = 0; i < 2; i++) c.Caja(Hueso.Puesto, Arpillera, new Vector3(-0.56f, 0.13f + i * 0.2f, 0.3f), new Vector3(0.26f, 0.2f, 0.3f), new Vector3(0f, i * 20f, 0f), 0.06f);
                    break;
                case "lampara":
                    c.Aro(Hueso.Objeto, Metal, new Vector3(0f, -0.02f, 0f), 0.045f, 0.01f, new Vector3(90f, 0f, 0f));
                    c.Cono(Hueso.Objeto, Veta, new Vector3(0f, -0.085f, 0f), 0.075f, 0.03f, 0.05f);
                    c.Pieza(Hueso.Objeto, SP.Enemigos.MallaProcedural.Cilindro(0.045f, 0.1f, 10), Fuego, new Vector3(0f, -0.16f, 0f), default, null, true);
                    for (int i = 0; i < 4; i++)
                    {
                        float a = i * Mathf.PI * 0.5f + 0.78f;
                        c.Barra(Hueso.Objeto, Negro, new Vector3(Mathf.Cos(a) * 0.058f, -0.11f, Mathf.Sin(a) * 0.058f), new Vector3(Mathf.Cos(a) * 0.058f, -0.215f, Mathf.Sin(a) * 0.058f), 0.007f);
                    }
                    c.Cilindro(Hueso.Objeto, Veta, new Vector3(0f, -0.235f, 0f), 0.072f, 0.045f, default, 10);
                    // mostrador de la lampisteria
                    c.Caja(Hueso.Puesto, Madera, new Vector3(-0.42f, H * 0.45f, 0.42f), new Vector3(0.6f, 0.05f, 0.32f), new Vector3(0f, -35f, 0f));
                    c.Caja(Hueso.Puesto, Madera * 0.75f, new Vector3(-0.42f, H * 0.22f, 0.42f), new Vector3(0.54f, H * 0.44f, 0.24f), new Vector3(0f, -35f, 0f));
                    for (int i = 0; i < 3; i++)
                    {
                        var q = new Vector3(-0.42f, H * 0.45f, 0.42f) + Quaternion.Euler(0f, -35f, 0f) * new Vector3(-0.2f + i * 0.2f, 0f, 0f);
                        c.Cilindro(Hueso.Puesto, Veta, q + Vector3.up * 0.05f, 0.055f, 0.04f);
                        c.Pieza(Hueso.Puesto, SP.Enemigos.MallaProcedural.Cilindro(0.035f, 0.08f, 8), Fuego, q + Vector3.up * 0.11f, default, null, true);
                        c.Cono(Hueso.Puesto, Veta, q + Vector3.up * 0.17f, 0.055f, 0.02f, 0.04f);
                    }
                    break;
                case "barreno":
                    c.Caja(Hueso.Objeto, c.Detalle * 0.85f, new Vector3(0f, 0f, 0f), new Vector3(0.13f, 0.14f, 0.3f), default, 0.03f);
                    c.Cilindro(Hueso.Objeto, Metal, new Vector3(0f, 0f, 0.22f), 0.045f, 0.16f, new Vector3(90f, 0f, 0f), 10);
                    c.Cilindro(Hueso.Objeto, Metal * 1.2f, new Vector3(0f, 0f, 0.55f), 0.018f, 0.52f, new Vector3(90f, 0f, 0f));
                    c.Cono(Hueso.Objeto, Negro, new Vector3(0f, 0f, 0.84f), 0.032f, 0.005f, 0.08f, new Vector3(90f, 0f, 0f));
                    c.Caja(Hueso.Objeto, Negro, new Vector3(0f, -0.11f, -0.07f), new Vector3(0.04f, 0.1f, 0.05f));
                    c.Barra(Hueso.Objeto, Negro, new Vector3(-0.1f, -0.05f, 0.12f), new Vector3(0.1f, -0.05f, 0.12f), 0.018f);
                    c.Barra(Hueso.Objeto, Negro, new Vector3(0f, -0.06f, -0.14f), new Vector3(0.12f, -0.4f, -0.34f), 0.022f);
                    c.AgarreI = new Vector3(-0.08f, -0.05f, 0.12f); c.AgarreD = new Vector3(0f, -0.1f, -0.07f);
                    // bloque de roca salina con los agujeros
                    c.Caja(Hueso.Puesto, Roca * 1.2f, new Vector3(-0.18f, 0.55f, 1.35f), new Vector3(0.62f, 1.1f, 0.3f), default, 0.05f);
                    c.Caja(Hueso.Puesto, SalRosa, new Vector3(-0.58f, 0.2f, 1.2f), new Vector3(0.3f, 0.4f, 0.2f), new Vector3(0f, -18f, 6f), 0.05f);
                    c.Barra(Hueso.Puesto, SalRosa, new Vector3(-0.44f, 0.95f, 1.51f), new Vector3(0.08f, 0.7f, 1.51f), 0.035f);
                    c.Barra(Hueso.Puesto, Sal, new Vector3(-0.44f, 0.52f, 1.51f), new Vector3(0.08f, 0.28f, 1.51f), 0.03f);
                    c.Cilindro(Hueso.Puesto, Negro, new Vector3(0.03f, H * 0.6f, 1.2f), 0.04f, 0.03f, new Vector3(90f, 0f, 0f));
                    c.Cilindro(Hueso.Puesto, Negro, new Vector3(0.03f, H * 0.43f, 1.2f), 0.04f, 0.03f, new Vector3(90f, 0f, 0f));
                    break;
                case "martillo_geologo":
                    c.Cilindro(Hueso.Objeto, c.Detalle, new Vector3(0f, 0f, 0.1f), 0.02f, 0.3f, new Vector3(90f, 0f, 0f));
                    c.Caja(Hueso.Objeto, Metal, new Vector3(0f, -0.01f, 0.26f), new Vector3(0.065f, 0.15f, 0.07f), default, 0.01f);
                    c.Cono(Hueso.Objeto, Metal, new Vector3(0f, 0.085f, 0.26f), 0.022f, 0.004f, 0.08f);
                    // muestra en la mano izquierda, con un cristal
                    c.Esfera(Hueso.ManoI, Roca * 1.2f, new Vector3(0f, -c.LMano * 0.9f, 0.02f), 0.055f, new Vector3(1f, 0.85f, 1.1f), 7);
                    c.Cono(Hueso.ManoI, new Color(0.4f, 0.85f, 0.95f), new Vector3(0f, -c.LMano * 0.9f - 0.065f, 0.02f), 0.004f, 0.026f, 0.06f);
                    // afloramiento estratificado
                    for (int i = 0; i < 4; i++)
                        c.Caja(Hueso.Puesto, i % 2 == 0 ? Oxido : Arpillera, new Vector3(-0.04f * i, 0.045f + i * 0.08f, 0.68f + i * 0.02f), new Vector3(0.6f - i * 0.09f, 0.08f, 0.4f - i * 0.05f), new Vector3(0f, i * 7f, 0f), 0.025f);
                    c.Barra(Hueso.Puesto, Sal, new Vector3(-0.55f, 0f, 0.35f), new Vector3(-0.55f, 0.75f, 0.35f), 0.018f);
                    for (int i = 0; i < 4; i++) c.Cilindro(Hueso.Puesto, Oxido, new Vector3(-0.55f, 0.1f + i * 0.18f, 0.35f), 0.023f, 0.08f);
                    break;
                case "bloque_sal":
                    // origen = cara inferior del bloque
                    c.Caja(Hueso.Objeto, SalRosa, new Vector3(0f, 0.1f, 0f), new Vector3(0.42f, 0.2f, 0.26f), default, 0.035f);
                    c.Caja(Hueso.Objeto, Sal, new Vector3(0f, 0.12f, 0f), new Vector3(0.43f, 0.025f, 0.27f));
                    c.AgarreI = new Vector3(-0.22f, 0.07f, 0f); c.AgarreD = new Vector3(0.22f, 0.07f, 0f);
                    // pila de bloques
                    for (int i = 0; i < 2; i++) c.Caja(Hueso.Puesto, i == 0 ? Sal : SalRosa, new Vector3(0f, 0.1f + i * 0.205f, 0.56f), new Vector3(0.44f, 0.2f, 0.28f), new Vector3(0f, i * 6f, 0f), 0.035f);
                    c.Caja(Hueso.Puesto, Sal, new Vector3(-0.5f, 0.1f, 0.52f), new Vector3(0.44f, 0.2f, 0.28f), new Vector3(0f, -14f, 0f), 0.035f);
                    break;
            }
        }

        public override void Rutina(CuerpoCivil c, Pose p, float t)
        {
            float H = c.H;
            p.puesto = true;
            switch (c.Ficha.Rutina)
            {
                case "picar_veta":
                    {
                        // levanta despacio por detras, golpea rapido y queda clavado
                        float u = Pose.Ciclo(t, 2f);
                        float golpe = Pose.Rampa(u, 0.55f, 0.8f), carga = 1f - Pose.Rampa(u, 0.05f, 0.5f);
                        float k = u < 0.52f ? carga : golpe;   // 1 = clavado, 0 = arriba
                        p.pieI = new Vector3(-0.03f, 0f, 0.12f); p.pieD = new Vector3(0.04f, 0f, -0.08f); p.bajar = 0.05f + 0.14f * k;
                        p.inclinar = -8f + 34f * k; p.girar = 16f * (1f - k); p.cabezaX = -6f + 16f * k;
                        p.Objeto(Vector3.Lerp(new Vector3(0.09f, 0.72f, 0.1f), new Vector3(0.02f, 0.5f, 0.23f), k), new Vector3(Mathf.Lerp(-30f, 102f, k), 0f, 0f));
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-1f, -0.5f, 0f); p.poloD = new Vector3(1f, -0.5f, 0f);
                        break;
                    }
                case "empujar_vagoneta":
                    {
                        // dos envites por ciclo: toma carrera hacia atras y empuja con todo el cuerpo
                        float u = Pose.Ciclo(t, 4f);
                        float empuje = Pose.Rampa(u, 0.3f, 0.7f) - Pose.Rampa(u, 0.75f, 1f);
                        float paso = Pose.Onda(t, 1.333f);
                        p.bajar = 0.08f + 0.16f * empuje; p.inclinar = 6f + 30f * empuje; p.cabezaX = -4f - 22f * empuje; p.ladear = 6f * Pose.Onda(t, 4f);
                        p.pieI = new Vector3(-0.03f, 0.04f * Mathf.Max(0f, paso) * empuje, 0.04f + 0.03f * empuje);
                        p.pieD = new Vector3(0.03f, 0.04f * Mathf.Max(0f, -paso) * empuje, -0.04f - 0.14f * empuje);
                        p.Objeto(new Vector3(0f, c.LPierna / H + 0.02f, 0.2f + 0.15f * empuje), Vector3.zero);
                        p.agarraI = p.agarraD = true;
                        break;
                    }
                case "rastrillar_sal":
                    {
                        // tira el rastrillo hacia si, corriendo la tira de lado
                        float s = Pose.Onda(t, 2f), q = Pose.Onda(t, 4f);
                        float largo = (c.Ficha.Pierna + 0.1f) * H;
                        var cabeza = new Vector3(0.28f * q, 0f, 0.92f + 0.22f * s);
                        var dir = new Vector3(-0.18f * q, 0.84f, -0.52f).normalized;
                        var mango = cabeza + dir * largo;
                        p.caderaZ = 0.03f * s; p.caderaX = 0.04f * q; p.bajar = 0.08f - 0.03f * s;
                        p.pieI = new Vector3(-0.03f, 0f, 0.09f); p.pieD = new Vector3(0.03f, 0f, -0.07f);
                        p.inclinar = 14f + 11f * s; p.girar = 18f * q; p.cabezaX = 14f; p.cabezaY = 10f * q;
                        p.Objeto(mango / H, Quaternion.FromToRotation(Vector3.up, dir).eulerAngles);
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-1f, -0.6f, -0.3f); p.poloD = new Vector3(1f, -0.6f, -0.3f);
                        break;
                    }
                case "asentar_bolsa":
                    {
                        // golpea la bolsa contra la mesa, dos sacudidas y media vuelta para verla
                        float salto = Pose.Vaiven(t, 0.8f), mira = Pose.Onda(t, 4f);
                        p.bajar = 0.05f - 0.04f * salto; p.inclinar = 14f - 12f * salto; p.cabezaX = 20f - 14f * salto;
                        p.girar = 9f * mira; p.ladear = 4f * Pose.Onda(t, 1.333f);
                        p.Objeto(new Vector3(0.05f * mira, 0.51f + 0.15f * salto, 0.27f), new Vector3(0f, 25f * mira, 8f * Pose.Onda(t, 1.333f)));
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-1f, -0.4f, 0f); p.poloD = new Vector3(1f, -0.4f, 0f);
                        break;
                    }
                case "revisar_lampara":
                    {
                        // sube la lampara a la cara, le da unos toques a la mecha y la baja
                        float u = Pose.Ciclo(t, 4f) * 4f;
                        float sube = Pose.Rampa(u, 0.2f, 1.2f) - Pose.Rampa(u, 2.8f, 3.8f);
                        float toca = Pose.Rampa(u, 1f, 1.5f) - Pose.Rampa(u, 2.5f, 3f);
                        p.inclinar = 6f - 4f * sube; p.cabezaX = 20f - 22f * sube; p.cabezaY = 18f * sube; p.girar = 10f * sube;
                        p.ManoD(Mathf.Lerp(0.17f, 0.1f, sube), Mathf.Lerp(0.48f, 0.83f, sube), Mathf.Lerp(0.14f, 0.23f, sube));
                        p.poloD = new Vector3(1f, -0.5f, 0f);
                        var reposo = new Vector3(-0.15f, 0.46f, 0.12f);
                        var mecha = new Vector3(0.0f + 0.025f * Pose.Onda(t, 0.5f), 0.7f, 0.22f);
                        var mi = Vector3.Lerp(reposo, mecha, toca); p.ManoI(mi.x, mi.y, mi.z); p.poloI = new Vector3(-1f, -0.5f, 0f);
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero;
                        break;
                    }
                case "barrenar_roca":
                    {
                        // vibra mientras perfora; cambia del agujero alto al bajo agachandose
                        float bajo = Pose.Rampa(Pose.Vaiven(t, 4f), 0.25f, 0.75f);
                        float tiembla = Pose.Onda(t, 0.5f), mete = Pose.Vaiven(t, 2f);
                        p.bajar = 0.08f + 0.22f * bajo; p.pieI = new Vector3(-0.04f, 0f, 0.13f); p.pieD = new Vector3(0.05f, 0f, -0.12f);
                        p.inclinar = 8f + 12f * bajo + 1.5f * tiembla; p.girar = 14f; p.cabezaY = -12f; p.cabezaX = 4f + 10f * bajo;
                        p.Objeto(new Vector3(0.04f, 0.61f - 0.19f * bajo + 0.008f * tiembla, 0.17f + 0.05f * mete), new Vector3(0f, -3f, 0f));
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-1f, -0.6f, 0f); p.poloD = new Vector3(1f, -0.3f, -0.5f);
                        break;
                    }
                case "examinar_muestra":
                    {
                        // en cuclillas golpea el estrato; despues se para y mira la muestra contra el sol
                        float u = Pose.Ciclo(t, 4f) * 4f;
                        float alza = Pose.Rampa(u, 1.7f, 2.6f) - Pose.Rampa(u, 2.9f, 4f);
                        float toc = Pose.Vaiven(t, 0.5f) * (1f - alza);
                        p.bajar = 0.4f * (1f - alza) + 0.02f; p.pieI = new Vector3(-0.02f, 0f, 0.1f); p.pieD = new Vector3(0.02f, 0f, -0.06f);
                        p.inclinar = Mathf.Lerp(32f, -6f, alza); p.cabezaX = Mathf.Lerp(16f, -22f, alza); p.cabezaY = -16f * alza;
                        var golpe = new Vector3(0.14f, 0.4f + 0.12f * toc, 0.27f);
                        var md = Vector3.Lerp(golpe, new Vector3(0.18f, 0.5f, 0.08f), alza); p.ManoD(md.x, md.y, md.z);
                        var mi = Vector3.Lerp(new Vector3(-0.08f, 0.27f, 0.27f), new Vector3(-0.09f, 0.95f, 0.24f), alza); p.ManoI(mi.x, mi.y, mi.z + 0.1f * Mathf.Sin(alza * Mathf.PI));
                        p.poloI = new Vector3(-1f, -0.5f, 0f); p.poloD = new Vector3(1f, -0.3f, -0.6f);
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero; p.objetoGiro = new Vector3(Mathf.Lerp(48f - 40f * toc, 0f, alza), -10f, 0f);
                        break;
                    }
                case "apilar_bloques":
                    {
                        // de la cabeza a la pila y de vuelta, pasando por delante de la cara
                        float u = Pose.Ciclo(t, 4f) * 4f;
                        float frente = Pose.Rampa(u, 0.3f, 1.2f) - Pose.Rampa(u, 2.8f, 3.7f);
                        float baja = Pose.Rampa(u, 1f, 1.9f) - Pose.Rampa(u, 2.1f, 3f);
                        float cima = (c.AltoHombro + c.LCuello + c.HCabeza) / H + 0.01f;
                        var arriba = new Vector3(0f, cima, 0f);
                        var adelante = new Vector3(0f, 0.68f, 0.3f);
                        var pila = new Vector3(0f, 0.41f / H, 0.56f / H);
                        var pos = Vector3.Lerp(Vector3.Lerp(arriba, adelante, frente), pila, baja);
                        pos.z += 0.08f * Mathf.Sin(frente * Mathf.PI);
                        p.bajar = 0.34f * baja; p.inclinar = 40f * baja; p.cabezaX = 14f * frente; p.girar = 8f * Pose.Onda(t, 4f) * (1f - frente);
                        p.pieI = new Vector3(-0.03f, 0f, 0.07f); p.pieD = new Vector3(0.03f, 0f, -0.05f);
                        p.Objeto(pos, Vector3.zero);
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-1f, -0.3f, 0f); p.poloD = new Vector3(1f, -0.3f, 0f);
                        break;
                    }
            }
        }
    }
}
