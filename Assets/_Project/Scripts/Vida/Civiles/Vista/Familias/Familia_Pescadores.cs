using UnityEngine;

namespace SP.Vida.Gente
{
    // Pescadores y puerto.
    [FamiliaVida("pescadores", "civiles")]
    public sealed class Familia_Pescadores : FamiliaCivil
    {
        static readonly Color Metal = new Color(0.62f, 0.65f, 0.7f), Negro = new Color(0.08f, 0.08f, 0.09f), Blanco = new Color(0.93f, 0.93f, 0.9f),
            Rojo = new Color(0.8f, 0.15f, 0.1f), Madera = new Color(0.5f, 0.33f, 0.18f), Oscura = new Color(0.3f, 0.19f, 0.1f),
            Soga = new Color(0.82f, 0.68f, 0.4f), Red_ = new Color(0.16f, 0.38f, 0.3f), Agua = new Color(0.18f, 0.45f, 0.62f),
            Pez = new Color(0.55f, 0.66f, 0.74f), Arpillera = new Color(0.68f, 0.55f, 0.33f);

        static readonly Vector3 EjeCana = new Vector3(0f, 0.75f, 0.66f).normalized;

        public override void Vestir(CuerpoCivil c)
        {
            float H = c.H;
            switch (c.Ficha.Objeto)
            {
                case "cana":
                    {
                        var punta = EjeCana * 1.5f;
                        c.Barra(Hueso.Objeto, Oscura, EjeCana * -0.18f, EjeCana * 0.3f, 0.022f);
                        c.Barra(Hueso.Objeto, Madera, EjeCana * 0.3f, punta, 0.012f);
                        c.Cilindro(Hueso.Objeto, Metal, EjeCana * 0.12f + new Vector3(0f, -0.035f, 0.03f), 0.035f, 0.035f, new Vector3(0f, 0f, 90f));
                        c.Barra(Hueso.Objeto, Blanco, punta, punta + new Vector3(0f, -1.18f, 0.12f), 0.004f, 4);
                        c.Esfera(Hueso.Objeto, Rojo, punta + new Vector3(0f, -1.18f, 0.12f), 0.035f, null, 8);
                        c.AgarreD = Vector3.zero; c.AgarreI = EjeCana * 0.24f;
                        // muelle, bita para sentarse, agua y balde con la pesca
                        for (int i = -2; i <= 2; i++) c.Caja(Hueso.Puesto, i % 2 == 0 ? Madera : Madera * 0.85f, new Vector3(i * 0.2f, 0.015f, -0.05f), new Vector3(0.18f, 0.03f, 0.9f));
                        c.Cilindro(Hueso.Puesto, Oscura, new Vector3(0f, H * 0.1f, -0.1f), 0.16f, H * 0.2f, default, 10);
                        c.Caja(Hueso.Puesto, Agua, new Vector3(0f, 0.012f, 0.95f), new Vector3(1.3f, 0.024f, 0.9f));
                        c.Cilindro(Hueso.Puesto, Metal, new Vector3(0.48f, 0.15f, 0.1f), 0.13f, 0.24f, default, 10);
                        c.Capsula(Hueso.Puesto, Pez, new Vector3(0.48f, 0.33f, 0.1f), 0.035f, 0.22f, new Vector3(0f, 0f, 20f));
                        break;
                    }
                case "red":
                    {
                        // atarraya: cono de cordeles que cuelga de la mano, con plomos en el borde
                        const float largo = 0.52f, radio = 0.25f;
                        c.Esfera(Hueso.Objeto, Red_, Vector3.zero, 0.055f, null, 8);
                        for (int i = 0; i < 10; i++)
                        {
                            float a = i * Mathf.PI * 0.2f;
                            var b = new Vector3(Mathf.Cos(a) * radio, -largo, Mathf.Sin(a) * radio);
                            c.Barra(Hueso.Objeto, Red_, Vector3.zero, b, 0.008f, 4);
                            c.Esfera(Hueso.Objeto, Negro, b, 0.022f, null, 6);
                        }
                        c.Aro(Hueso.Objeto, Red_, new Vector3(0f, -largo, 0f), radio, 0.012f);
                        c.Aro(Hueso.Objeto, Red_, new Vector3(0f, -largo * 0.66f, 0f), radio * 0.66f, 0.009f);
                        c.Aro(Hueso.Objeto, Red_, new Vector3(0f, -largo * 0.33f, 0f), radio * 0.33f, 0.009f);
                        c.AgarreD = Vector3.zero; c.AgarreI = new Vector3(-0.07f, -0.14f, 0f);
                        c.Caja(Hueso.Puesto, Agua, new Vector3(0f, 0.012f, 1.15f), new Vector3(1.6f, 0.024f, 1.1f));
                        for (int i = 0; i < 4; i++) c.Cilindro(Hueso.Puesto, Oscura, new Vector3(-0.75f + i * 0.5f, 0.11f, 0.55f), 0.05f, 0.22f);
                        break;
                    }
                case "cuchillo_fileteo":
                    {
                        c.Cilindro(Hueso.Objeto, Negro, Vector3.zero, 0.022f, 0.12f, new Vector3(90f, 0f, 0f));
                        c.Caja(Hueso.Objeto, Metal, new Vector3(0f, 0f, 0.15f), new Vector3(0.012f, 0.05f, 0.19f));
                        float alto = H * 0.5f;
                        c.Caja(Hueso.Puesto, Madera, new Vector3(0f, alto, 0.42f), new Vector3(0.8f, 0.05f, 0.38f));
                        for (int i = -1; i <= 1; i += 2) c.Caja(Hueso.Puesto, Oscura, new Vector3(i * 0.35f, alto * 0.5f, 0.42f), new Vector3(0.05f, alto, 0.3f));
                        c.Capsula(Hueso.Puesto, Pez, new Vector3(-0.04f, alto + 0.06f, 0.36f), 0.05f, 0.34f, new Vector3(0f, 0f, 90f));
                        c.Cono(Hueso.Puesto, Pez * 0.8f, new Vector3(-0.25f, alto + 0.06f, 0.36f), 0.065f, 0.01f, 0.1f, new Vector3(0f, 0f, -90f));
                        for (int i = 0; i < 3; i++) c.Capsula(Hueso.Puesto, Pez, new Vector3(0.28f, alto + 0.055f + i * 0.015f, 0.34f + i * 0.08f), 0.028f, 0.2f, new Vector3(0f, 25f, 90f));
                        c.Cilindro(Hueso.Puesto, Metal, new Vector3(-0.55f, 0.16f, 0.3f), 0.14f, 0.32f, default, 10);
                        break;
                    }
                case "fardo":
                    {
                        // centro del fardo corrido respecto del punto de apoyo en el hombro
                        var m = new Vector3(0f, 0.12f, 0.08f);
                        c.Caja(Hueso.Objeto, Arpillera, m, new Vector3(0.3f, 0.3f, 0.46f), default, 0.09f);
                        c.Caja(Hueso.Objeto, Oscura, m + new Vector3(0f, 0f, -0.11f), new Vector3(0.315f, 0.315f, 0.035f), default, 0.01f);
                        c.Caja(Hueso.Objeto, Oscura, m + new Vector3(0f, 0f, 0.11f), new Vector3(0.315f, 0.315f, 0.035f), default, 0.01f);
                        c.AgarreI = m + new Vector3(-0.17f, -0.1f, 0.04f); c.AgarreD = m + new Vector3(0.17f, -0.1f, 0.04f);
                        // estiba a la izquierda y cajon a la derecha
                        for (int i = 0; i < 3; i++) c.Caja(Hueso.Puesto, i == 1 ? Arpillera * 0.85f : Arpillera, new Vector3(-0.68f, 0.15f, -0.08f + i * 0.28f), new Vector3(0.42f, 0.3f, 0.27f), default, 0.08f);
                        c.Caja(Hueso.Puesto, Madera, new Vector3(0.75f, 0.25f, 0.15f), new Vector3(0.42f, 0.5f, 0.42f), new Vector3(0f, 15f, 0f), 0.01f);
                        break;
                    }
                case "cabo":
                    for (int i = 0; i < 5; i++) c.Aro(Hueso.Objeto, i % 2 == 0 ? Soga : Soga * 0.85f, new Vector3((i - 2) * 0.022f, -0.13f, 0f), 0.15f - (i % 2) * 0.012f, 0.026f, new Vector3(0f, 0f, 88f));
                    // bita de amarre y el tramo que falta enrollar
                    c.Caja(Hueso.Puesto, Madera * 0.9f, new Vector3(0f, 0.02f, 0.75f), new Vector3(1.1f, 0.04f, 0.6f));
                    c.Cilindro(Hueso.Puesto, Negro, new Vector3(0.45f, 0.17f, 0.75f), 0.09f, 0.3f, default, 10);
                    c.Cilindro(Hueso.Puesto, Negro, new Vector3(0.45f, 0.34f, 0.75f), 0.14f, 0.06f, default, 10);
                    c.Barra(Hueso.Puesto, Soga, new Vector3(0.45f, 0.25f, 0.68f), new Vector3(0.1f, 0.05f, 0.45f), 0.022f);
                    c.Barra(Hueso.Puesto, Soga, new Vector3(0.1f, 0.05f, 0.45f), new Vector3(-0.35f, 0.05f, 0.6f), 0.022f);
                    break;
                case "farol":
                    {
                        c.Aro(Hueso.Objeto, Negro, new Vector3(0f, -0.035f, 0f), 0.04f, 0.009f, new Vector3(90f, 0f, 0f));
                        c.Cono(Hueso.Objeto, Rojo, new Vector3(0f, -0.11f, 0f), 0.11f, 0.02f, 0.08f);
                        c.Pieza(Hueso.Objeto, SP.Enemigos.MallaProcedural.Cilindro(0.065f, 0.15f, 8), new Color(1f, 0.85f, 0.35f), new Vector3(0f, -0.225f, 0f), default, null, true);
                        for (int i = 0; i < 4; i++)
                        {
                            float a = i * Mathf.PI * 0.5f;
                            var o = new Vector3(Mathf.Cos(a) * 0.078f, 0f, Mathf.Sin(a) * 0.078f);
                            c.Barra(Hueso.Objeto, Negro, o + Vector3.up * -0.14f, o + Vector3.up * -0.31f, 0.009f);
                        }
                        c.Cilindro(Hueso.Objeto, Rojo, new Vector3(0f, -0.32f, 0f), 0.095f, 0.045f, default, 10);
                        // el faro, atras y a un costado
                        for (int i = 0; i < 5; i++) c.Cono(Hueso.Puesto, i % 2 == 0 ? Blanco : Rojo, new Vector3(-1.02f, 0.17f + i * 0.34f, -0.4f), 0.27f - i * 0.028f, 0.242f - i * 0.028f, 0.34f);
                        c.Cilindro(Hueso.Puesto, Negro, new Vector3(-1.02f, 1.73f, -0.4f), 0.18f, 0.05f, default, 10);
                        c.Pieza(Hueso.Puesto, SP.Enemigos.MallaProcedural.Cilindro(0.11f, 0.17f, 8), new Color(1f, 0.9f, 0.45f), new Vector3(-1.02f, 1.84f, -0.4f), default, null, true);
                        c.Cono(Hueso.Puesto, Rojo, new Vector3(-1.02f, 1.99f, -0.4f), 0.17f, 0.01f, 0.14f);
                        break;
                    }
                case "mazo_calafate":
                    {
                        c.Cilindro(Hueso.Objeto, Madera, new Vector3(0f, 0f, 0.08f), 0.02f, 0.26f, new Vector3(90f, 0f, 0f));
                        c.Cilindro(Hueso.Objeto, Oscura, new Vector3(0f, 0f, 0.22f), 0.055f, 0.21f, default, 10);
                        for (int i = -1; i <= 1; i += 2) c.Cilindro(Hueso.Objeto, Metal, new Vector3(0f, i * 0.075f, 0.22f), 0.059f, 0.022f, default, 10);
                        // casco dado vuelta sobre caballetes, con la quilla arriba
                        float alto = H * 0.34f;
                        c.Esfera(Hueso.Puesto, new Color(0.22f, 0.45f, 0.5f), new Vector3(0f, alto, 0.58f), 0.19f, new Vector3(3.8f, 1f, 1f), 14);
                        c.Caja(Hueso.Puesto, Madera, new Vector3(0f, alto - 0.02f, 0.58f), new Vector3(1.4f, 0.03f, 0.39f), default, 0.008f);
                        c.Caja(Hueso.Puesto, Negro, new Vector3(0f, alto + 0.19f, 0.58f), new Vector3(1.3f, 0.045f, 0.035f));
                        c.Caja(Hueso.Puesto, Blanco, new Vector3(0f, alto + 0.1f, 0.42f), new Vector3(0.8f, 0.025f, 0.02f));
                        for (int i = -1; i <= 1; i += 2) c.Caja(Hueso.Puesto, Oscura, new Vector3(i * 0.42f, (alto - 0.16f) * 0.5f, 0.58f), new Vector3(0.08f, alto - 0.16f, 0.34f));
                        // hierro de calafatear, clavado en la junta donde apoya la mano izquierda
                        c.Barra(Hueso.Puesto, Metal, new Vector3(-0.06f * H, alto + 0.14f, 0.43f), new Vector3(-0.06f * H, H * 0.5f + 0.02f, 0.3f), 0.016f);
                        break;
                    }
                case "remo":
                    {
                        float abajo = -(c.LPierna + 0.1f * H);
                        c.Barra(Hueso.Objeto, Madera, new Vector3(0f, abajo + 0.3f, 0f), new Vector3(0f, 0.36f, 0f), 0.022f);
                        c.Caja(Hueso.Objeto, Rojo, new Vector3(0f, abajo + 0.17f, 0f), new Vector3(0.17f, 0.33f, 0.03f), default, 0.012f);
                        c.Cilindro(Hueso.Objeto, Oscura, new Vector3(0f, 0.37f, 0f), 0.026f, 0.12f, new Vector3(0f, 0f, 90f));
                        c.AgarreD = Vector3.zero; c.AgarreI = new Vector3(0f, 0.25f, 0f);
                        // bote chico alrededor, sobre el agua
                        var casco = new Color(0.82f, 0.3f, 0.18f);
                        c.Caja(Hueso.Puesto, Agua, new Vector3(0f, 0.008f, 0f), new Vector3(1.7f, 0.016f, 1.7f));
                        c.Caja(Hueso.Puesto, Oscura, new Vector3(0f, 0.035f, 0f), new Vector3(0.56f, 0.04f, 1.0f));
                        for (int i = -1; i <= 1; i += 2)
                        {
                            c.Caja(Hueso.Puesto, casco, new Vector3(i * 0.31f, 0.13f, -0.02f), new Vector3(0.05f, 0.2f, 1.0f), new Vector3(0f, 0f, -i * 14f));
                            c.Caja(Hueso.Puesto, casco, new Vector3(i * 0.17f, 0.13f, 0.66f), new Vector3(0.05f, 0.2f, 0.48f), new Vector3(0f, -i * 42f, 0f));
                        }
                        c.Caja(Hueso.Puesto, casco, new Vector3(0f, 0.13f, -0.53f), new Vector3(0.66f, 0.2f, 0.05f));
                        c.Caja(Hueso.Puesto, Madera, new Vector3(0f, H * 0.17f, -0.07f), new Vector3(0.6f, 0.045f, 0.22f));
                        break;
                    }
            }
        }

        public override void Rutina(CuerpoCivil c, Pose p, float t)
        {
            float H = c.H;
            float u = Mathf.Repeat(t, 4f);
            p.puesto = true;
            switch (c.Ficha.Rutina)
            {
                case "pescar_cana":
                    {
                        // espera meciendo la cana; a los 2 s pica: tiron y vuelta lenta
                        float tiron = Pose.Rampa(u, 2f, 2.5f) * (1f - Pose.Rampa(u, 2.9f, 3.9f));
                        p.Sentado(0.45f, 0.17f);
                        p.inclinar = 12f - 24f * tiron + 3f * Pose.Onda(t, 2f);
                        p.cabezaX = 10f - 22f * tiron; p.cabezaY = 16f * Pose.Onda(t, 4f) * (1f - tiron);
                        p.Objeto(new Vector3(0.04f, 0.37f + 0.14f * tiron + 0.012f * Pose.Onda(t, 1.333f), 0.2f - 0.07f * tiron),
                            new Vector3(24f - 42f * tiron + 3f * Pose.Onda(t, 1.333f), 0f, 0f));
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-1f, -0.7f, -0.2f); p.poloD = new Vector3(1f, -0.7f, -0.2f);
                        break;
                    }
                case "lanzar_red":
                    {
                        float junta = Pose.Rampa(u, 0f, 1.5f) * (1f - Pose.Rampa(u, 1.5f, 2.2f));
                        float tira = Pose.Rampa(u, 1.6f, 2.3f) * (1f - Pose.Rampa(u, 2.9f, 4f));
                        p.pieI = new Vector3(-0.05f, 0f, 0.09f); p.pieD = new Vector3(0.05f, 0f, -0.08f);
                        p.bajar = 0.08f + 0.12f * junta;
                        p.girar = -48f * junta + 18f * tira; p.caderaGiro = -12f * junta + 6f * tira;
                        p.inclinar = 8f + 14f * junta + 6f * tira; p.cabezaY = 30f * junta; p.cabezaX = 8f * junta - 6f * tira;
                        var pos = new Vector3(0.1f, 0.54f, 0.19f) + new Vector3(-0.2f, -0.03f, -0.04f) * junta + new Vector3(-0.07f, 0.17f, 0.13f) * tira;
                        p.Objeto(pos, new Vector3(-105f * tira, -20f * junta, 0f));
                        p.agarraD = true; p.poloD = new Vector3(1f, -0.7f, -0.3f);
                        // la izquierda sostiene un pliegue y despues acompana el lanzamiento
                        p.ManoI(-0.1f - 0.1f * junta + 0.06f * tira, 0.5f + 0.13f * tira, 0.16f + 0.12f * tira);
                        break;
                    }
                case "eviscerar_pescado":
                    {
                        // tres tajos a lo largo del pescado y un envion al balde de la izquierda
                        float tajo = Pose.Onda(t, 1f);
                        float tirar = Pose.Rampa(u, 2.7f, 3.2f) * (1f - Pose.Rampa(u, 3.4f, 4f));
                        p.inclinar = 17f + 3f * Pose.Onda(t, 2f); p.girar = -38f * tirar;
                        p.cabezaX = 22f - 10f * tirar; p.cabezaY = -30f * tirar + 7f * tajo;
                        float base_ = 0.5f + 0.06f / H;
                        var izq = Vector3.Lerp(new Vector3(-0.1f, base_, 0.22f), new Vector3(-0.3f, 0.52f, 0.14f), tirar);
                        p.ManoI(izq.x, izq.y, izq.z);
                        p.ManoD(0.04f + 0.075f * tajo, base_ + 0.02f + 0.015f * Mathf.Abs(Pose.Onda(t, 2f)), 0.19f + 0.015f * tajo);
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero; p.objetoGiro = new Vector3(28f, -35f, 0f);
                        break;
                    }
                case "cargar_fardos":
                    {
                        // del hombro a la estiba de la izquierda, girando la cintura, y de vuelta
                        float k = Pose.Rampa(u, 0.4f, 1.9f) * (1f - Pose.Rampa(u, 2.3f, 3.8f));
                        float hombro = c.AltoHombro / H, giro = -62f * k;
                        p.bajar = 0.02f + 0.38f * k; p.inclinar = 5f + 32f * k; p.girar = giro * 0.8f; p.caderaGiro = giro * 0.3f;
                        p.cabezaX = -4f + 14f * k; p.cabezaY = -22f * (1f - k); p.ladear = -7f * (1f - k);
                        p.pieI = new Vector3(-0.07f * k, 0.03f * Mathf.Sin(k * Mathf.PI), 0.03f * k); p.pieD = new Vector3(0.02f, 0f, -0.04f * k);
                        var arriba = new Vector3(c.AnchoHombros * 0.5f / H * 0.85f, hombro + 0.035f, 0.03f);
                        var abajo = Quaternion.Euler(0f, giro, 0f) * new Vector3(0f, 0.27f, 0.26f);
                        var pos = Vector3.Lerp(arriba, abajo, k) + new Vector3(0f, 0f, 0.14f * Mathf.Sin(k * Mathf.PI));
                        p.Objeto(pos, new Vector3(-10f * (1f - k), giro, 0f));
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-1f, -1f, 0f); p.poloD = new Vector3(1f, -1f, 0f);
                        break;
                    }
                case "adujar_cabo":
                    {
                        // la derecha traza una vuelta grande cada 2 s y la cierra sobre el rollo
                        float a = Pose.Ciclo(t, 2f) * Mathf.PI * 2f;
                        p.inclinar = 8f + 7f * Mathf.Sin(a); p.ladear = 6f * Mathf.Sin(a); p.girar = 9f * Mathf.Cos(a);
                        p.cabezaX = 12f + 8f * Mathf.Sin(a); p.cabezaY = 12f * Mathf.Cos(a);
                        p.pieI = new Vector3(-0.05f, 0f, 0f); p.pieD = new Vector3(0.05f, 0f, 0f); p.bajar = 0.04f + 0.04f * Pose.Vaiven(t, 2f);
                        p.ManoI(-0.11f, 0.6f, 0.2f); p.poloD = new Vector3(1f, -1f, 0f);
                        p.ManoD(0.1f + 0.17f * Mathf.Cos(a), 0.62f + 0.17f * Mathf.Sin(a), 0.22f + 0.05f * Mathf.Sin(a));
                        p.objeto = true; p.objetoEnManoI = true; p.objetoPos = Vector3.zero;
                        break;
                    }
                case "senalar_farol":
                    {
                        // pasea el farol en alto y hace visera con la otra mano
                        float s = Pose.Onda(t, 4f);
                        float ojos = (c.AltoHombro + c.LCuello + c.HCabeza * 0.6f) / H;
                        p.girar = 24f * s; p.ladear = -5f * s; p.cabezaY = 18f * s; p.cabezaX = -5f;
                        p.pieI = new Vector3(-0.04f, 0f, 0f); p.pieD = new Vector3(0.04f, 0f, 0f);
                        p.ManoD(0.22f + 0.1f * s, 0.95f + 0.06f * Pose.Onda(t, 2f, 0.25f), 0.14f - 0.05f * s); p.poloD = new Vector3(1f, -0.3f, 0f);
                        var q = Quaternion.Euler(0f, 30f * s, 0f) * new Vector3(-0.04f, 0f, 0.1f);
                        p.ManoI(q.x, ojos, q.z); p.poloI = new Vector3(-1f, -0.4f, 0f);
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero; p.objetoGiro = new Vector3(0f, 24f * s, 10f * Pose.Onda(t, 2f));
                        break;
                    }
                case "calafatear_casco":
                    {
                        // golpe seco cada 0.8 s sobre el hierro; a mitad de ciclo se agacha a mirar la junta
                        float golpe = Pose.Vaiven(t, 0.8f);
                        float mira = Pose.Vaiven(t, 4f);
                        p.bajar = 0.12f + 0.08f * mira; p.pieI = new Vector3(-0.04f, 0f, 0.04f); p.pieD = new Vector3(0.04f, 0f, -0.06f);
                        p.inclinar = 14f + 9f * mira + 3f * golpe; p.ladear = -5f * mira; p.cabezaX = 14f + 5f * golpe; p.cabezaY = -12f * mira;
                        p.ManoI(-0.06f, 0.5f, 0.29f / H);
                        p.ManoD(0.12f + 0.05f * golpe, 0.47f + 0.1f * golpe, 0.22f - 0.02f * golpe); p.poloD = new Vector3(1f, -0.6f, -0.3f);
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero; p.objetoGiro = new Vector3(25f - 70f * golpe, -42f, 0f);
                        break;
                    }
                case "remar_bote":
                    {
                        // palada por la derecha cada 2 s: entra adelante, tira atras y vuelve por el aire
                        float a = Pose.Ciclo(t, 2f) * Mathf.PI * 2f;
                        float z = Mathf.Cos(a), alza = Mathf.Max(0f, -Mathf.Sin(a));
                        p.Sentado(0.5f, 0.16f);
                        p.inclinar = 6f + 18f * z; p.girar = -10f * z + 6f; p.cabezaX = -4f - 6f * z; p.cabezaY = 6f * Mathf.Sin(a);
                        var mano = new Vector3(0.09f, 0.4f + 0.05f * alza, 0.17f + 0.09f * z);
                        var pala = new Vector3(0.62f, -0.48f + 0.2f * alza, 0.5f * z).normalized;
                        p.Objeto(mano, Quaternion.FromToRotation(Vector3.up, -pala).eulerAngles);
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-1f, -0.6f, -0.3f); p.poloD = new Vector3(1f, -0.6f, -0.3f);
                        break;
                    }
            }
        }
    }
}
