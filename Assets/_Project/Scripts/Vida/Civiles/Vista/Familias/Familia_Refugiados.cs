using UnityEngine;

namespace SP.Vida.Gente
{
    // Refugiados y heridos.
    [FamiliaVida("refugiados", "civiles")]
    public sealed class Familia_Refugiados : FamiliaCivil
    {
        static readonly Color Metal = new Color(0.55f, 0.57f, 0.6f), Negro = new Color(0.08f, 0.08f, 0.09f), Blanco = new Color(0.9f, 0.88f, 0.82f),
            Madera = new Color(0.5f, 0.35f, 0.2f), Lona = new Color(0.62f, 0.54f, 0.38f), Manta = new Color(0.55f, 0.24f, 0.2f),
            Raya = new Color(0.82f, 0.72f, 0.52f), Cuero = new Color(0.36f, 0.23f, 0.14f), Piedra = new Color(0.45f, 0.44f, 0.42f);

        public override void Vestir(CuerpoCivil c)
        {
            float H = c.H, t = c.LTorso, w = c.AnchoTorso, d = c.ProfTorso;
            switch (c.Ficha.Objeto)
            {
                case "bebe":
                    c.Capsula(Hueso.Objeto, Blanco, Vector3.zero, 0.085f, 0.4f, new Vector3(0f, 0f, 78f), 10);
                    c.Cilindro(Hueso.Objeto, Lona, new Vector3(-0.05f, -0.01f, 0f), 0.09f, 0.04f, new Vector3(0f, 0f, 78f), 10);
                    c.Esfera(Hueso.Objeto, Raya, new Vector3(0.18f, 0.06f, -0.015f), 0.08f);
                    c.Esfera(Hueso.Objeto, new Color(0.84f, 0.62f, 0.5f), new Vector3(0.19f, 0.075f, 0.03f), 0.056f);
                    for (int i = -1; i <= 1; i += 2) c.Caja(Hueso.Objeto, Negro, new Vector3(0.19f + i * 0.018f, 0.082f, 0.086f), new Vector3(0.016f, 0.005f, 0.004f));
                    c.AgarreI = new Vector3(-0.11f, -0.07f, 0f); c.AgarreD = new Vector3(0.11f, -0.05f, 0f);
                    // bolso con lo poco que pudo sacar, colgado a la cadera
                    {
                        float x = -(c.AnchoCadera * 0.5f + 0.11f);
                        c.Caja(Hueso.Cadera, Lona, new Vector3(x, -0.08f, -0.02f), new Vector3(0.2f, 0.26f, 0.32f), default, 0.07f);
                        c.Cilindro(Hueso.Cadera, Manta, new Vector3(x, 0.1f, -0.02f), 0.07f, 0.4f, new Vector3(90f, 0f, 0f), 10);
                        c.Barra(Hueso.Columna2, Cuero, new Vector3(w * 0.4f, t * 0.5f, d * 0.5f), new Vector3(x + 0.06f, -t * 0.4f, d * 0.55f), 0.012f);
                    }
                    break;
                case "atado":
                    {
                        // origen = espalda: el bulto queda detras (-Z)
                        c.Esfera(Hueso.Objeto, Lona, new Vector3(0f, 0.02f, -0.13f), 0.19f, new Vector3(1.35f, 1.15f, 0.72f), 12);
                        c.Esfera(Hueso.Objeto, Lona * 0.85f, new Vector3(0f, 0.25f, -0.12f), 0.06f, null, 8);
                        c.Cilindro(Hueso.Objeto, Manta, new Vector3(0f, 0.31f, -0.13f), 0.08f, 0.56f, new Vector3(0f, 0f, 90f), 10);
                        for (int i = -1; i <= 1; i += 2)
                        {
                            c.Cilindro(Hueso.Objeto, Cuero, new Vector3(i * 0.16f, 0.31f, -0.13f), 0.084f, 0.03f, new Vector3(0f, 0f, 90f), 10);
                            c.Barra(Hueso.Columna2, Cuero, new Vector3(i * w * 0.3f, t * 0.5f, -d * 0.45f), new Vector3(i * w * 0.34f, t * 0.42f, d * 0.55f), 0.014f);
                            c.Barra(Hueso.Columna2, Cuero, new Vector3(i * w * 0.34f, t * 0.42f, d * 0.55f), new Vector3(i * w * 0.3f, -t * 0.05f, d * 0.55f), 0.014f);
                        }
                        c.Cilindro(Hueso.Objeto, Metal, new Vector3(0.27f, -0.12f, -0.13f), 0.075f, 0.11f, default, 10);
                        c.Barra(Hueso.Objeto, Negro, new Vector3(0.27f, -0.07f, -0.13f), new Vector3(0.23f, 0.08f, -0.13f), 0.008f);
                        break;
                    }
                case "muletas":
                    {
                        // origen = entre las empunaduras; la punta de goma apoya en el piso
                        float sx = c.AnchoHombros * 0.5f + 0.01f, piso = -(c.LPierna + 0.07f * H), axila = t - 0.14f * H;
                        for (int i = -1; i <= 1; i += 2)
                        {
                            var mano = new Vector3(i * sx, 0f, 0f);
                            var punta = new Vector3(i * (sx + 0.015f), piso + 0.035f, 0.04f);
                            var alto = new Vector3(i * (sx - 0.04f), axila, -0.27f);
                            c.Barra(Hueso.Objeto, Madera, punta, mano, 0.024f);
                            c.Barra(Hueso.Objeto, Madera, mano, alto, 0.024f);
                            c.Barra(Hueso.Objeto, Cuero, alto + new Vector3(-0.07f, 0f, 0f), alto + new Vector3(0.07f, 0f, 0f), 0.033f);
                            c.Barra(Hueso.Objeto, Negro, mano + new Vector3(-0.05f, 0f, 0f), mano + new Vector3(0.05f, 0f, 0f), 0.022f);
                            c.Cilindro(Hueso.Objeto, Negro, new Vector3(punta.x, piso + 0.02f, punta.z), 0.035f, 0.04f);
                        }
                        c.AgarreI = new Vector3(-sx, 0f, 0f); c.AgarreD = new Vector3(sx, 0f, 0f);
                        break;
                    }
                case "cantimplora":
                    c.Cilindro(Hueso.Objeto, new Color(0.34f, 0.42f, 0.28f), Vector3.zero, 0.085f, 0.055f, new Vector3(90f, 0f, 0f), 12);
                    c.Cilindro(Hueso.Objeto, Metal, new Vector3(0f, 0.1f, 0f), 0.022f, 0.04f);
                    c.Aro(Hueso.Objeto, Cuero, Vector3.zero, 0.087f, 0.01f, new Vector3(90f, 0f, 0f));
                    c.Barra(Hueso.Columna2, Cuero, new Vector3(-w * 0.45f, t * 0.5f, d * 0.4f), new Vector3(w * 0.5f, -t * 0.45f, d * 0.6f), 0.01f);
                    break;
                case "carro":
                    {
                        // origen = travesano de las manijas
                        float piso = -(c.LPierna + 0.02f * H), rueda = 0.26f, eje = piso + rueda, caja = eje + 0.12f;
                        c.Barra(Hueso.Objeto, Madera, new Vector3(-0.32f, 0f, 0f), new Vector3(0.32f, 0f, 0f), 0.022f);
                        for (int i = -1; i <= 1; i += 2)
                        {
                            c.Barra(Hueso.Objeto, Madera, new Vector3(i * 0.3f, 0f, 0f), new Vector3(i * 0.34f, caja, 0.3f), 0.024f);
                            c.Cilindro(Hueso.Objeto, Negro, new Vector3(i * 0.43f, eje, 0.68f), rueda, 0.05f, new Vector3(0f, 0f, 90f), 16);
                            c.Cilindro(Hueso.Objeto, Madera, new Vector3(i * 0.43f, eje, 0.68f), rueda * 0.6f, 0.06f, new Vector3(0f, 0f, 90f), 12);
                            c.Caja(Hueso.Objeto, Madera * 0.85f, new Vector3(i * 0.36f, caja + 0.1f, 0.68f), new Vector3(0.04f, 0.16f, 0.78f));
                        }
                        c.Caja(Hueso.Objeto, Madera, new Vector3(0f, caja, 0.68f), new Vector3(0.74f, 0.05f, 0.8f));
                        c.Barra(Hueso.Objeto, Madera, new Vector3(0f, caja, 1.0f), new Vector3(0f, piso + 0.12f, 1.02f), 0.025f);
                        c.Caja(Hueso.Objeto, Cuero, new Vector3(-0.15f, caja + 0.15f, 0.52f), new Vector3(0.36f, 0.25f, 0.34f), default, 0.03f);
                        c.Caja(Hueso.Objeto, new Color(0.25f, 0.34f, 0.4f), new Vector3(-0.13f, caja + 0.35f, 0.54f), new Vector3(0.3f, 0.14f, 0.28f), new Vector3(0f, 12f, 0f), 0.025f);
                        c.Cilindro(Hueso.Objeto, Raya, new Vector3(0f, caja + 0.19f, 0.92f), 0.14f, 0.7f, new Vector3(0f, 0f, 90f), 12);
                        // silla patas arriba
                        c.Caja(Hueso.Objeto, Madera, new Vector3(0.18f, caja + 0.19f, 0.6f), new Vector3(0.28f, 0.04f, 0.28f));
                        for (int i = 0; i < 4; i++) c.Barra(Hueso.Objeto, Madera, new Vector3(0.07f + (i % 2) * 0.22f, caja + 0.2f, 0.49f + (i / 2) * 0.22f), new Vector3(0.07f + (i % 2) * 0.22f, caja + 0.5f, 0.49f + (i / 2) * 0.22f), 0.018f);
                        c.AgarreI = new Vector3(-0.24f, 0f, 0f); c.AgarreD = new Vector3(0.24f, 0f, 0f);
                        break;
                    }
                case "manta":
                    {
                        // la manta va puesta: hombros, espalda y faldon hasta las rodillas
                        c.Cono(Hueso.Columna2, Manta, new Vector3(0f, t * 0.12f, -d * 0.12f), w * 0.86f, w * 0.48f, t * 0.82f, default, 14);
                        c.Cono(Hueso.Columna1, Manta, new Vector3(0f, t * 0.1f, -d * 0.12f), w * 0.9f, w * 0.82f, t * 0.62f, default, 14);
                        c.Cono(Hueso.Cadera, Manta, new Vector3(0f, -c.LPierna * 0.2f, -d * 0.15f), c.AnchoCadera * 1.25f, c.AnchoCadera * 0.95f, c.LPierna * 0.56f, default, 14);
                        c.Cono(Hueso.Cadera, Raya, new Vector3(0f, -c.LPierna * 0.39f, -d * 0.15f), c.AnchoCadera * 1.24f, c.AnchoCadera * 1.19f, c.LPierna * 0.07f, default, 14);
                        // pano caido sobre los hombros, bordes cruzados al frente y franjas: se lee como manta y no como vestido
                        c.Cono(Hueso.Columna2, Manta * 0.85f, new Vector3(0f, t * 0.32f, -d * 0.15f), c.AnchoHombros * 0.78f, w * 0.4f, t * 0.5f, default, 6);
                        c.Cono(Hueso.Columna2, Raya, new Vector3(0f, t * 0.11f, -d * 0.15f), c.AnchoHombros * 0.8f, c.AnchoHombros * 0.77f, t * 0.09f, default, 6);
                        c.Barra(Hueso.Columna2, Raya, new Vector3(-w * 0.32f, t * 0.55f, d * 0.5f), new Vector3(w * 0.2f, -t * 0.4f, d * 0.95f), 0.022f);
                        c.Barra(Hueso.Columna2, Raya, new Vector3(w * 0.32f, t * 0.55f, d * 0.5f), new Vector3(w * 0.02f, t * 0.12f, d * 0.95f), 0.022f);
                        break;
                    }
                case "pava":
                    {
                        // origen = manija
                        c.Cono(Hueso.Objeto, Metal, new Vector3(0f, -0.12f, 0f), 0.085f, 0.06f, 0.12f, default, 12);
                        c.Esfera(Hueso.Objeto, Negro, new Vector3(0f, -0.055f, 0f), 0.02f, null, 8);
                        c.Barra(Hueso.Objeto, Metal, new Vector3(0f, -0.13f, 0.06f), new Vector3(0f, -0.06f, 0.14f), 0.016f);
                        c.Barra(Hueso.Objeto, Negro, new Vector3(0f, -0.07f, -0.06f), new Vector3(0f, 0f, -0.02f), 0.01f);
                        c.Barra(Hueso.Objeto, Negro, new Vector3(0f, 0f, -0.02f), new Vector3(0f, 0f, 0.03f), 0.012f);
                        c.Barra(Hueso.Objeto, Negro, new Vector3(0f, 0f, 0.03f), new Vector3(0f, -0.07f, 0.05f), 0.01f);
                        // atadito de lena colgado a la izquierda
                        {
                            float x = -(c.AnchoCadera * 0.5f + 0.16f);
                            for (int i = 0; i < 5; i++) c.Barra(Hueso.Cadera, i % 2 == 0 ? Madera : Madera * 0.75f, new Vector3(x + (i % 3) * 0.045f - 0.05f, -0.01f + (i / 3) * 0.06f + (i % 2) * 0.02f, -0.36f), new Vector3(x + (i % 3) * 0.045f - 0.05f, -0.01f + (i / 3) * 0.06f, 0.3f + (i % 2) * 0.05f), 0.028f);
                            c.Barra(Hueso.Columna2, Cuero, new Vector3(w * 0.4f, t * 0.5f, d * 0.5f), new Vector3(x + 0.04f, -t * 0.4f, d * 0.55f), 0.012f);
                        }
                        // fogon con olla
                        const float z = 0.56f;
                        for (int i = 0; i < 6; i++) { float a = i * Mathf.PI / 3f; c.Esfera(Hueso.Puesto, Piedra, new Vector3(Mathf.Cos(a) * 0.19f, 0.04f, z + Mathf.Sin(a) * 0.19f), 0.06f, new Vector3(1f, 0.75f, 1f), 7); }
                        c.Barra(Hueso.Puesto, Madera * 0.7f, new Vector3(-0.17f, 0.03f, z - 0.08f), new Vector3(0.1f, 0.08f, z + 0.06f), 0.025f);
                        c.Barra(Hueso.Puesto, Madera * 0.7f, new Vector3(0.17f, 0.03f, z - 0.08f), new Vector3(-0.1f, 0.08f, z + 0.06f), 0.025f);
                        for (int i = -1; i <= 1; i++) c.Cono(Hueso.Puesto, i == 0 ? new Color(1f, 0.75f, 0.15f) : new Color(1f, 0.4f, 0.05f), new Vector3(i * 0.08f, 0.11f, z - 0.08f + i * i * 0.03f), 0.045f, 0.004f, 0.14f, default, 7);
                        c.Cilindro(Hueso.Puesto, Negro, new Vector3(0f, 0.24f, z), 0.13f, 0.15f, default, 12);
                        c.Aro(Hueso.Puesto, Metal, new Vector3(0f, 0.32f, z), 0.13f, 0.015f);
                        for (int i = 0; i < 3; i++) c.Esfera(Hueso.Puesto, Blanco, new Vector3(0.03f - i * 0.035f, 0.39f + i * 0.08f, z + 0.02f), 0.03f + i * 0.008f, null, 7);
                        break;
                    }
                case "foto":
                    {
                        // origen = borde de arriba; la imagen mira al frente
                        c.Caja(Hueso.Objeto, Blanco, new Vector3(0f, -0.14f, 0f), new Vector3(0.23f, 0.29f, 0.016f), default, 0.004f);
                        c.Caja(Hueso.Objeto, new Color(0.4f, 0.55f, 0.65f), new Vector3(0f, -0.13f, 0.01f), new Vector3(0.19f, 0.23f, 0.004f));
                        c.Caja(Hueso.Objeto, new Color(0.25f, 0.3f, 0.2f), new Vector3(0f, -0.215f, 0.014f), new Vector3(0.14f, 0.06f, 0.004f), default, 0.002f);
                        c.Caja(Hueso.Objeto, new Color(0.8f, 0.58f, 0.45f), new Vector3(0f, -0.135f, 0.016f), new Vector3(0.08f, 0.1f, 0.004f));
                        c.Caja(Hueso.Objeto, Cuero, new Vector3(0f, -0.078f, 0.018f), new Vector3(0.1f, 0.035f, 0.004f));
                        for (int i = -1; i <= 1; i += 2) c.Caja(Hueso.Objeto, Negro, new Vector3(i * 0.02f, -0.125f, 0.02f), new Vector3(0.012f, 0.012f, 0.002f));
                        c.AgarreI = new Vector3(-0.12f, -0.17f, -0.01f); c.AgarreD = new Vector3(0.12f, -0.17f, -0.01f);
                        break;
                    }
            }
        }

        public override void Rutina(CuerpoCivil c, Pose p, float t)
        {
            float H = c.H, hombro = c.AltoHombro / H, cad = c.LPierna / H;
            float boca = (c.AltoHombro + c.LCuello + c.HCabeza * 0.28f) / H, frente = (c.AltoHombro + c.LCuello + c.HCabeza * 0.7f) / H;
            float cara = c.HCabeza * 0.5f / H;
            switch (c.Ficha.Rutina)
            {
                case "acunar_bebe":
                    {
                        float s = Pose.Onda(t, 2f), beso = Pose.Vaiven(t, 4f);
                        p.caderaX = 0.022f * s; p.ladear = 5f * s; p.girar = 14f * Pose.Onda(t, 4f);
                        p.inclinar = 2f + 9f * beso; p.cabezaX = 16f + 16f * beso; p.cabezaY = 9f + 6f * s;
                        p.Objeto(new Vector3(0.04f * s, cad + 0.1f + 0.05f * beso + 0.012f * Pose.Onda(t, 1f), 0.15f), new Vector3(0f, 10f * s, 6f + 11f * s));
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-1f, -0.7f, -0.3f); p.poloD = new Vector3(1f, -0.7f, -0.3f);
                        break;
                    }
                case "acomodar_atado":
                    {
                        float u = Pose.Ciclo(t, 4f) * 4f;
                        // 0-1.8 s: dos envioncitos para subir el bulto; 2-4 s: se seca la frente
                        float envion = u < 1.8f ? Mathf.Pow(Mathf.Sin(u / 0.9f * Mathf.PI), 2f) : 0f;
                        float seca = Pose.Rampa(u, 1.8f, 2.7f) - Pose.Rampa(u, 3.1f, 4f);
                        p.bajar = 0.03f + 0.12f * envion; p.inclinar = 8f + 16f * envion - 8f * seca;
                        p.cabezaX = 10f * envion - 8f * seca; p.cabezaY = -14f * seca + 6f * Pose.Onda(t, 4f);
                        var correaI = new Vector3(-0.09f, hombro - 0.16f + 0.05f * envion, 0.13f);
                        var correaD = new Vector3(0.09f, correaI.y, 0.13f);
                        var sien = new Vector3(0.02f + 0.06f * Pose.Onda(t, 1f) * seca, frente - 0.07f, cara + 0.1f);
                        var md = Vector3.Lerp(correaD, sien, seca) + new Vector3(0.09f, 0f, 0.08f) * Mathf.Sin(seca * Mathf.PI);
                        p.ManoI(correaI.x, correaI.y, correaI.z); p.ManoD(md.x, md.y, md.z);
                        p.poloI = new Vector3(-0.3f, -1f, 0f); p.poloD = new Vector3(0.4f, -1f, 0f);
                        break;
                    }
                case "avanzar_muletas":
                    {
                        float s = Pose.Onda(t, 2f), sube = Mathf.Max(0f, Pose.Onda(t, 2f, 0.25f));
                        p.Objeto(new Vector3(0f, cad + 0.07f + 0.025f * sube, 0.19f + 0.085f * s), Vector3.zero);
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-1f, 0f, -0.6f); p.poloD = new Vector3(1f, 0f, -0.6f);
                        float cuerpo = Pose.Onda(t, 2f, -0.22f);
                        p.caderaZ = 0.045f * cuerpo; p.inclinar = 12f - 7f * cuerpo; p.bajar = 0.035f + 0.025f * sube;
                        p.pieI = new Vector3(0f, 0f, 0.055f * cuerpo);
                        p.pieD = new Vector3(0.01f, 0.07f + 0.012f * cuerpo, -0.07f + 0.04f * cuerpo);
                        p.cabezaX = 6f + 12f * sube; p.cabezaY = 12f * Pose.Onda(t, 4f); p.ladear = -4f * Pose.Vaiven(t, 2f);
                        break;
                    }
                case "beber_cantimplora":
                    {
                        float u = Pose.Ciclo(t, 4f) * 4f;
                        float k = Pose.Rampa(u, 0.3f, 1.3f) - Pose.Rampa(u, 2.5f, 3.5f);
                        float trago = k > 0.95f ? Mathf.Sin((u - 1.3f) * Mathf.PI * 2f / 0.5f) : 0f;
                        var cintura = new Vector3(0.17f, cad + 0.07f, 0.13f);
                        var labios = new Vector3(0.05f, boca - 0.06f, cara + 0.11f);
                        var md = Vector3.Lerp(cintura, labios, k) + new Vector3(0.05f, 0f, 0.07f) * Mathf.Sin(k * Mathf.PI);
                        p.ManoD(md.x, md.y, md.z); p.poloD = new Vector3(1f, -0.7f, 0f);
                        p.ManoI(0.02f + 0.01f * Pose.Onda(t, 2f), cad + c.Ficha.Torso * 0.5f + 0.012f * Pose.Onda(t, 1.333f), 0.13f); p.poloI = new Vector3(-1f, -0.5f, 0f);
                        p.objeto = true; p.objetoEnManoD = true;
                        p.objetoPos = Vector3.Lerp(Vector3.zero, new Vector3(-0.025f, 0.03f, -0.035f), k);
                        p.objetoGiro = new Vector3(-65f * k - 5f * trago, 0f, 20f * k);
                        p.cabezaX = 16f * (1f - k) - 17f * k + 2f * trago; p.cabezaY = -26f * (1f - k);
                        p.inclinar = 6f - 11f * k; p.ladear = -5f * (1f - k); p.girar = -8f * (1f - k);
                        break;
                    }
                case "empujar_carro_enseres":
                    {
                        float u = Pose.Ciclo(t, 4f) * 4f;
                        // 0-2 s: empuja con el peso del cuerpo (dos pasos); 2-4 s: para, se seca el sudor y mira atras
                        float empuje = Pose.Rampa(u, 0f, 0.5f) - Pose.Rampa(u, 1.6f, 2.2f);
                        float seca = Pose.Rampa(u, 2f, 2.9f) - Pose.Rampa(u, 3f, 4f);
                        float paso = u < 2f ? Mathf.Sin(u * Mathf.PI) : 0f;
                        p.inclinar = 2f + 24f * empuje; p.bajar = 0.02f + 0.09f * empuje; p.caderaZ = 0.04f * empuje;
                        p.pieI = new Vector3(0f, 0.035f * Mathf.Max(0f, paso), 0.07f * paso);
                        p.pieD = new Vector3(0f, 0.035f * Mathf.Max(0f, -paso), -0.07f * paso);
                        var carro = new Vector3(0f, cad + 0.02f, 0.25f + 0.07f * empuje);
                        p.Objeto(carro, Vector3.zero);
                        p.agarraD = true; p.poloI = new Vector3(-1f, -0.5f, -0.3f); p.poloD = new Vector3(1f, -0.5f, -0.6f);
                        var mango = carro + c.AgarreI / H;
                        var sudor = new Vector3(-0.04f + 0.05f * Pose.Onda(t, 1f) * seca, frente - 0.04f, cara + 0.09f);
                        var mi = Vector3.Lerp(mango, sudor, seca) + new Vector3(-0.09f, 0f, 0.08f) * Mathf.Sin(seca * Mathf.PI);
                        p.ManoI(mi.x, mi.y, mi.z);
                        p.girar = -20f * seca; p.cabezaY = -38f * seca; p.cabezaX = 10f * empuje - 6f * seca;
                        break;
                    }
                case "abrigarse_manta":
                    {
                        float u = Pose.Ciclo(t, 4f) * 4f;
                        float sopla = Pose.Rampa(u, 1.6f, 2.3f) - Pose.Rampa(u, 3.2f, 3.9f);
                        float tira = Pose.Vaiven(t, 1.333f) * (1f - sopla);
                        var pecho = new Vector3(0.035f + 0.075f * tira, hombro - 0.15f - 0.025f * tira, 0.17f);
                        var labios = new Vector3(0.03f, boca - 0.06f, cara + 0.1f);
                        var m = Vector3.Lerp(pecho, labios, sopla);
                        p.ManoI(-m.x, m.y, m.z); p.ManoD(m.x, m.y - 0.012f, m.z);
                        p.poloI = new Vector3(-1f, -1f, 0f); p.poloD = new Vector3(1f, -1f, 0f);
                        p.ladear = 3.5f * Pose.Onda(t, 0.5f); p.girar = 9f * Pose.Onda(t, 4f); p.cabezaY = 12f * Pose.Onda(t, 4f, 0.25f) * (1f - sopla);
                        p.inclinar = 8f + 9f * sopla - 4f * tira; p.cabezaX = 4f + 16f * sopla; p.bajar = 0.05f + 0.07f * sopla;
                        break;
                    }
                case "hervir_agua":
                    {
                        p.puesto = true;
                        float u = Pose.Ciclo(t, 4f) * 4f;
                        float vierte = Pose.Rampa(u, 0.5f, 1.5f) - Pose.Rampa(u, 2.6f, 3.6f);
                        float aire = Pose.Onda(t, 0.8f) * (1f - vierte);
                        p.bajar = 0.38f; p.pieI = new Vector3(-0.02f, 0f, 0.09f); p.pieD = new Vector3(0.02f, 0f, -0.07f);
                        p.inclinar = 18f + 10f * vierte; p.cabezaX = 14f + 6f * vierte; p.cabezaY = -14f * (1f - vierte); p.girar = -10f * (1f - vierte);
                        var md = Vector3.Lerp(new Vector3(0.18f, 0.37f, 0.14f), new Vector3(0.05f, 0.39f, 0.24f), vierte);
                        p.ManoD(md.x, md.y, md.z); p.poloD = new Vector3(1f, -0.3f, -0.5f);
                        p.ManoI(-0.11f - 0.04f * aire, 0.3f + 0.035f * aire, 0.2f); p.poloI = new Vector3(-1f, -0.3f, -0.5f);
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero;
                        p.objetoGiro = new Vector3(38f * vierte, -18f * vierte, 0f);
                        break;
                    }
                case "mostrar_foto":
                    {
                        float u = Pose.Ciclo(t, 4f) * 4f;
                        // muestra a la izquierda, despues a la derecha, y la acerca para mirarla
                        float giro = -42f * (Pose.Rampa(u, 0f, 0.7f) - Pose.Rampa(u, 1.2f, 2f)) + 42f * (Pose.Rampa(u, 1.2f, 2f) - Pose.Rampa(u, 2.5f, 3.1f));
                        float mira = Pose.Rampa(u, 2.5f, 3.1f) - Pose.Rampa(u, 3.4f, 4f);
                        var dir = Quaternion.Euler(0f, giro, 0f) * Vector3.forward;
                        var pos = new Vector3(0f, hombro + 0.045f - 0.075f * mira, 0f) + dir * (0.25f - 0.08f * mira);
                        p.Objeto(pos, new Vector3(-12f * mira, giro, 0f));
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-1f, -0.9f, 0f); p.poloD = new Vector3(1f, -0.9f, 0f);
                        p.girar = giro * 0.6f; p.cabezaY = giro * 0.4f; p.cabezaX = -5f + 27f * mira;
                        p.inclinar = 6f * mira - 2f; p.bajar = 0.02f + 0.03f * mira;
                        break;
                    }
            }
        }
    }
}
