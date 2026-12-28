using UnityEngine;

namespace SP.Vida.Gente
{
    // Transporte y taller.
    [FamiliaVida("transporte", "civiles")]
    public sealed class Familia_Transporte : FamiliaCivil
    {
        static readonly Color Metal = new Color(0.62f, 0.65f, 0.7f), Hierro = new Color(0.3f, 0.32f, 0.36f), Goma = new Color(0.07f, 0.07f, 0.08f),
            Blanco = new Color(0.93f, 0.93f, 0.9f), Rojo = new Color(0.78f, 0.13f, 0.08f), Amarillo = new Color(0.95f, 0.74f, 0.08f),
            Verde = new Color(0.14f, 0.42f, 0.28f), Azul = new Color(0.16f, 0.38f, 0.75f), Cuero = new Color(0.45f, 0.27f, 0.13f),
            Agua = new Color(0.45f, 0.75f, 0.9f), Madera = new Color(0.55f, 0.38f, 0.2f), Vidrio = new Color(0.6f, 0.8f, 0.88f);

        // Cubierta: el origen queda a la altura de las manos (porte empuja), arriba de todo; apoya en el piso.
        static float RadioCubierta(CuerpoCivil c) => (c.LPierna + 0.02f * c.H) * 0.48f;
        static float CentroCubierta(CuerpoCivil c) => -(c.LPierna + 0.02f * c.H) + RadioCubierta(c);
        const float RadioVolante = 0.19f;

        static void Rueda(CuerpoCivil c, Hueso h, Vector3 pos, float radio)
        {
            c.Cilindro(h, Goma, pos, radio, 0.14f, new Vector3(0f, 0f, 90f), 12);
            c.Cilindro(h, Metal, pos, radio * 0.45f, 0.16f, new Vector3(0f, 0f, 90f), 8);
        }

        public override void Vestir(CuerpoCivil c)
        {
            float H = c.H;
            switch (c.Ficha.Objeto)
            {
                case "llave_inglesa":
                    {
                        // llave grande: mango en la mano, mordaza en +Z (al hombro cuando camina)
                        c.Barra(Hueso.Objeto, Metal, new Vector3(0f, 0f, -0.08f), new Vector3(0f, 0f, 0.46f), 0.026f);
                        c.Barra(Hueso.Objeto, Rojo, new Vector3(0f, 0f, -0.09f), new Vector3(0f, 0f, 0.12f), 0.033f);
                        c.Caja(Hueso.Objeto, Metal, new Vector3(0f, 0f, 0.47f), new Vector3(0.05f, 0.17f, 0.07f), default, 0.01f);
                        for (int i = -1; i <= 1; i += 2) c.Caja(Hueso.Objeto, Metal, new Vector3(0f, i * 0.065f, 0.54f), new Vector3(0.05f, 0.042f, 0.1f), default, 0.008f);
                        c.AgarreD = new Vector3(0f, -0.02f, 0.16f);
                        // trompa de un auto con el capot abierto y el motor a la vista
                        float y = H * 0.37f, z = 0.27f * H + 0.2f;
                        c.Caja(Hueso.Puesto, Azul, new Vector3(0f, y - 0.14f, z), new Vector3(1.1f, 0.26f, 0.56f), default, 0.06f);
                        for (int i = -1; i <= 1; i += 2) { c.Caja(Hueso.Puesto, Azul * 0.85f, new Vector3(i * 0.46f, y, z), new Vector3(0.18f, 0.1f, 0.56f), default, 0.03f); Rueda(c, Hueso.Puesto, new Vector3(i * 0.54f, 0.2f, z), 0.2f); }
                        c.Caja(Hueso.Puesto, Hierro, new Vector3(0f, y + 0.02f, z - 0.05f), new Vector3(0.46f, 0.12f, 0.3f), default, 0.02f);
                        for (int i = 0; i < 4; i++) c.Cilindro(Hueso.Puesto, i == 1 ? Amarillo : Metal, new Vector3(-0.15f + i * 0.1f, y + 0.11f, z - 0.05f), 0.032f, 0.07f);
                        c.Esfera(Hueso.Puesto, Blanco, new Vector3(-0.48f, y + 0.07f, z - 0.26f), 0.05f);
                        c.Esfera(Hueso.Puesto, Blanco, new Vector3(0.48f, y + 0.07f, z - 0.26f), 0.05f);
                        break;
                    }
                case "cubierta":
                    {
                        float R = RadioCubierta(c), yc = CentroCubierta(c);
                        var centro = new Vector3(0f, yc, 0f);
                        c.Aro(Hueso.Objeto, Goma, centro, R - 0.07f, 0.14f, new Vector3(0f, 0f, 90f));
                        c.Cilindro(Hueso.Objeto, Metal, centro, R * 0.42f, 0.07f, new Vector3(0f, 0f, 90f), 12);
                        for (int i = -1; i <= 1; i += 2) c.Caja(Hueso.Objeto, Hierro, centro + new Vector3(i * 0.04f, 0f, 0f), new Vector3(0.012f, R * 0.75f, 0.035f));
                        c.Caja(Hueso.Objeto, Amarillo, centro + new Vector3(0f, R * 0.68f, 0f), new Vector3(0.15f, 0.05f, 0.05f));   // parche marcado con tiza
                        c.AgarreI = new Vector3(-0.09f, -0.02f, -0.12f); c.AgarreD = new Vector3(0.09f, -0.02f, -0.12f);
                        // pila de cubiertas al costado, batea con agua y cartel de gomeria
                        for (int i = 0; i < 4; i++) c.Aro(Hueso.Puesto, i % 2 == 0 ? Goma : Goma * 1.8f, new Vector3(-0.75f, 0.08f + i * 0.14f, 0.05f), 0.23f, 0.13f);
                        c.Caja(Hueso.Puesto, Hierro, new Vector3(0.68f, 0.14f, 0.25f), new Vector3(0.46f, 0.28f, 0.46f), default, 0.04f);
                        c.Caja(Hueso.Puesto, Agua, new Vector3(0.68f, 0.285f, 0.25f), new Vector3(0.4f, 0.015f, 0.4f));
                        c.Cilindro(Hueso.Puesto, Rojo, new Vector3(0.78f, 0.45f, -0.4f), 0.13f, 0.9f, default, 10);
                        c.Barra(Hueso.Puesto, Goma, new Vector3(0.78f, 0.9f, -0.4f), new Vector3(0.68f, 0.3f, 0.1f), 0.018f);
                        break;
                    }
                case "volante":
                    {
                        var inc = Quaternion.Euler(-40f, 0f, 0f);
                        c.Aro(Hueso.Objeto, Goma, Vector3.zero, RadioVolante, 0.038f, new Vector3(-40f, 0f, 0f));
                        for (int i = 0; i < 3; i++) c.Barra(Hueso.Objeto, Hierro, Vector3.zero, inc * (Quaternion.Euler(0f, 60f + i * 120f, 0f) * new Vector3(0f, 0f, RadioVolante)), 0.012f);
                        c.Cilindro(Hueso.Objeto, Rojo, Vector3.zero, 0.05f, 0.03f, new Vector3(-40f, 0f, 0f), 10);
                        c.AgarreI = inc * new Vector3(-RadioVolante * 0.87f, 0f, -RadioVolante * 0.5f); c.AgarreD = inc * new Vector3(RadioVolante * 0.87f, 0f, -RadioVolante * 0.5f);
                        // puesto de conductor: butaca, tablero bajo, palanca y espejo
                        float asiento = c.LPierna - 0.46f * (c.LPierna - c.AltoPie) - 0.09f;
                        c.Caja(Hueso.Puesto, Verde, new Vector3(0f, asiento, -0.1f), new Vector3(0.48f, 0.09f, 0.42f), default, 0.03f);
                        c.Caja(Hueso.Puesto, Verde, new Vector3(0f, asiento + 0.34f, -0.36f), new Vector3(0.48f, 0.66f, 0.09f), default, 0.04f);
                        c.Cilindro(Hueso.Puesto, Hierro, new Vector3(0f, asiento * 0.5f, -0.1f), 0.07f, asiento, default, 8);
                        c.Caja(Hueso.Puesto, Amarillo, new Vector3(0f, H * 0.14f, 0.68f), new Vector3(0.84f, H * 0.28f, 0.14f), default, 0.05f);
                        c.Caja(Hueso.Puesto, Goma, new Vector3(0f, H * 0.29f, 0.66f), new Vector3(0.86f, 0.06f, 0.2f), default, 0.02f);
                        for (int i = -1; i <= 1; i += 2) c.Esfera(Hueso.Puesto, Blanco, new Vector3(i * 0.3f, H * 0.18f, 0.76f), 0.07f);
                        c.Barra(Hueso.Puesto, Metal, new Vector3(0.42f, 0f, 0.15f), new Vector3(0.36f, asiento + 0.08f, 0.15f), 0.018f);
                        c.Esfera(Hueso.Puesto, Goma, new Vector3(0.36f, asiento + 0.1f, 0.15f), 0.045f);
                        c.Barra(Hueso.Puesto, Hierro, new Vector3(-0.62f, 0f, 0.55f), new Vector3(-0.62f, H * 0.8f, 0.55f), 0.02f);
                        c.Caja(Hueso.Puesto, Hierro, new Vector3(-0.62f, H * 0.8f, 0.55f), new Vector3(0.13f, 0.24f, 0.05f), default, 0.02f);
                        break;
                    }
                case "valija":
                    {
                        c.Caja(Hueso.Objeto, Cuero, new Vector3(0f, -0.23f, 0f), new Vector3(0.18f, 0.36f, 0.56f), default, 0.04f);
                        for (int i = -1; i <= 1; i += 2) c.Caja(Hueso.Objeto, Cuero * 0.55f, new Vector3(0f, -0.23f, i * 0.15f), new Vector3(0.19f, 0.37f, 0.035f));
                        c.Caja(Hueso.Objeto, Goma, new Vector3(0f, -0.005f, 0f), new Vector3(0.03f, 0.03f, 0.16f));
                        for (int i = -1; i <= 1; i += 2) c.Caja(Hueso.Objeto, Goma, new Vector3(0f, -0.03f, i * 0.075f), new Vector3(0.025f, 0.06f, 0.025f));
                        c.AgarreI = new Vector3(0f, -0.1f, -0.29f); c.AgarreD = new Vector3(0f, -0.1f, 0.29f);
                        // carro portaequipaje a la izquierda, con dos bultos y el arco
                        float x = -0.78f;
                        c.Caja(Hueso.Puesto, Hierro, new Vector3(x, 0.2f, 0.1f), new Vector3(0.6f, 0.06f, 0.75f), default, 0.015f);
                        for (int i = -1; i <= 1; i += 2)
                        {
                            for (int j = -1; j <= 1; j += 2) c.Cilindro(Hueso.Puesto, Goma, new Vector3(x + i * 0.24f, 0.08f, 0.1f + j * 0.3f), 0.08f, 0.06f, new Vector3(0f, 0f, 90f), 10);
                            c.Barra(Hueso.Puesto, Amarillo, new Vector3(x + i * 0.28f, 0.2f, -0.24f), new Vector3(x + i * 0.28f, 1.35f, -0.24f), 0.022f);
                        }
                        c.Barra(Hueso.Puesto, Amarillo, new Vector3(x - 0.28f, 1.35f, -0.24f), new Vector3(x + 0.28f, 1.35f, -0.24f), 0.022f);
                        c.Caja(Hueso.Puesto, Azul, new Vector3(x, 0.39f, 0.05f), new Vector3(0.52f, 0.3f, 0.6f), default, 0.04f);
                        c.Caja(Hueso.Puesto, Verde, new Vector3(x, 0.66f, 0.02f), new Vector3(0.44f, 0.22f, 0.48f), default, 0.04f);
                        break;
                    }
                case "rueda_bici":
                    {
                        const float R = 0.27f;
                        c.Aro(Hueso.Objeto, Goma, Vector3.zero, R, 0.045f, new Vector3(0f, 0f, 90f));
                        c.Aro(Hueso.Objeto, Metal, Vector3.zero, R - 0.033f, 0.018f, new Vector3(0f, 0f, 90f));
                        for (int i = 0; i < 6; i++) { var d = Quaternion.Euler(i * 30f, 0f, 0f) * new Vector3(0f, R - 0.03f, 0f); c.Barra(Hueso.Objeto, Metal, -d, d, 0.005f, 4); }
                        c.Cilindro(Hueso.Objeto, Hierro, Vector3.zero, 0.028f, 0.1f, new Vector3(0f, 0f, 90f));
                        c.Caja(Hueso.Objeto, Amarillo, new Vector3(0f, R * 0.66f, 0f), new Vector3(0.025f, 0.08f, 0.05f));
                        // centrador sobre banco y un cuadro de bicicleta colgado atras
                        float y = H * 0.52f, z = 0.25f * H;
                        c.Caja(Hueso.Puesto, Madera, new Vector3(0f, y - R - 0.08f, z), new Vector3(0.5f, 0.06f, 0.3f));
                        for (int i = -1; i <= 1; i += 2) c.Barra(Hueso.Puesto, Madera, new Vector3(i * 0.2f, 0f, z), new Vector3(i * 0.2f, y - R - 0.08f, z), 0.03f);
                        c.Barra(Hueso.Puesto, Azul, new Vector3(-0.07f, y - R - 0.08f, z + 0.06f), new Vector3(-0.07f, y, z + 0.02f), 0.02f);
                        Vector3 a = new Vector3(-0.95f, 0.95f, -0.5f), b = new Vector3(-0.45f, 0.95f, -0.5f), p = new Vector3(-0.62f, 0.55f, -0.5f), q = new Vector3(-1.05f, 0.55f, -0.5f);
                        c.Barra(Hueso.Puesto, Rojo, a, b, 0.025f); c.Barra(Hueso.Puesto, Rojo, b, p, 0.025f); c.Barra(Hueso.Puesto, Rojo, p, a, 0.025f);
                        c.Barra(Hueso.Puesto, Rojo, p, q, 0.022f); c.Barra(Hueso.Puesto, Rojo, q, a, 0.022f);
                        c.Barra(Hueso.Puesto, Hierro, new Vector3(-0.7f, 0f, -0.55f), new Vector3(-0.7f, 0.95f, -0.55f), 0.025f);
                        break;
                    }
                case "banderin":
                    {
                        c.Cilindro(Hueso.Objeto, Madera, new Vector3(0f, 0.17f, 0f), 0.016f, 0.48f);
                        c.Caja(Hueso.Objeto, Rojo, new Vector3(0.15f, 0.31f, 0f), new Vector3(0.28f, 0.19f, 0.012f));
                        // silbato en la mano izquierda y visera de la gorra de guarda
                        c.Cilindro(Hueso.ManoI, Metal, new Vector3(0f, -c.LMano * 0.9f, 0.02f), 0.022f, 0.08f, new Vector3(90f, 0f, 0f), 8);
                        float r = c.HCabeza * 0.5f;
                        c.Cilindro(Hueso.Cabeza, c.Ropa, new Vector3(0f, r * 1.88f, 0f), r * 1.12f, r * 0.6f, default, 12);
                        c.Cilindro(Hueso.Cabeza, c.Detalle, new Vector3(0f, r * 1.62f, 0f), r * 1.15f, r * 0.16f, default, 12);
                        c.Caja(Hueso.Cabeza, Goma, new Vector3(0f, r * 1.58f, r * 1.2f), new Vector3(r * 1.2f, r * 0.1f, r * 0.7f), default, r * 0.03f);
                        // vagon detras, anden y campana
                        c.Caja(Hueso.Puesto, Verde, new Vector3(-0.1f, 1.05f, -0.85f), new Vector3(1.9f, 1.5f, 0.18f), default, 0.05f);
                        for (int i = 0; i < 3; i++) c.Caja(Hueso.Puesto, Vidrio, new Vector3(-0.75f + i * 0.65f, 1.3f, -0.75f), new Vector3(0.42f, 0.4f, 0.02f));
                        for (int i = -1; i <= 1; i += 2) c.Cilindro(Hueso.Puesto, Hierro, new Vector3(-0.1f + i * 0.65f, 0.19f, -0.78f), 0.19f, 0.1f, new Vector3(90f, 0f, 0f), 12);
                        c.Caja(Hueso.Puesto, Amarillo, new Vector3(0f, 0.012f, -0.5f), new Vector3(1.9f, 0.024f, 0.12f));
                        break;
                    }
                case "mochila_termica":
                    {
                        float l = 0.25f * H;
                        c.Caja(Hueso.Objeto, c.Detalle, new Vector3(0f, 0.02f, -l * 0.3f), new Vector3(l, l * 1.1f, l * 0.56f), default, 0.035f);
                        c.Caja(Hueso.Objeto, Blanco, new Vector3(0f, 0.02f + l * 0.3f, -l * 0.3f), new Vector3(l * 1.03f, l * 0.12f, l * 0.59f));
                        c.Caja(Hueso.Objeto, Blanco, new Vector3(0f, -0.02f, -l * 0.59f), new Vector3(l * 0.45f, l * 0.35f, 0.012f));
                        // celular en la mano derecha
                        c.Caja(Hueso.ManoD, Goma, new Vector3(0f, -c.LMano * 0.8f, 0.035f), new Vector3(0.08f, 0.15f, 0.018f));
                        c.Caja(Hueso.ManoD, Agua, new Vector3(0f, -c.LMano * 0.8f, 0.046f), new Vector3(0.065f, 0.12f, 0.004f), default, 0f);
                        // puerta con timbre a la izquierda y la moto atras
                        c.Caja(Hueso.Puesto, Madera, new Vector3(-0.72f, 0.95f, 0.2f), new Vector3(0.1f, 1.9f, 0.55f), default, 0.02f);
                        c.Caja(Hueso.Puesto, Blanco, new Vector3(-0.66f, H * 0.66f, 0.38f), new Vector3(0.03f, 0.14f, 0.1f));
                        c.Esfera(Hueso.Puesto, Rojo, new Vector3(-0.64f, H * 0.66f, 0.38f), 0.028f);
                        for (int i = -1; i <= 1; i += 2) c.Cilindro(Hueso.Puesto, Goma, new Vector3(0.2f + i * 0.42f, 0.2f, -0.75f), 0.2f, 0.1f, new Vector3(90f, 0f, 0f), 12);
                        c.Caja(Hueso.Puesto, Rojo, new Vector3(0.2f, 0.36f, -0.75f), new Vector3(0.62f, 0.2f, 0.18f), default, 0.06f);
                        c.Barra(Hueso.Puesto, Hierro, new Vector3(0.62f, 0.2f, -0.75f), new Vector3(0.48f, 0.85f, -0.75f), 0.025f);
                        c.Barra(Hueso.Puesto, Goma, new Vector3(0.48f, 0.85f, -0.95f), new Vector3(0.48f, 0.85f, -0.55f), 0.02f);
                        break;
                    }
                case "balde":
                    {
                        c.Cono(Hueso.Objeto, c.Detalle, new Vector3(0f, -0.17f, 0f), 0.11f, 0.15f, 0.24f, default, 12);
                        c.Cilindro(Hueso.Objeto, Agua, new Vector3(0f, -0.048f, 0f), 0.135f, 0.012f, default, 12);
                        for (int i = 0; i < 4; i++) c.Esfera(Hueso.Objeto, Blanco, new Vector3(-0.07f + i * 0.045f, -0.035f, (i % 2) * 0.06f - 0.03f), 0.035f, null, 6);
                        for (int i = -1; i <= 1; i += 2) c.Barra(Hueso.Objeto, Metal, new Vector3(i * 0.145f, -0.055f, 0f), new Vector3(0f, 0f, 0f), 0.008f);
                        // trapo en la mano izquierda
                        c.Caja(Hueso.ManoI, Amarillo, new Vector3(0f, -c.LMano * 0.85f, 0f), new Vector3(0.17f, 0.07f, 0.19f), default, 0.025f);
                        // capot de un taxi delante, con espuma
                        float y = H * 0.4f, z = 0.27f * H + 0.2f;
                        c.Caja(Hueso.Puesto, Amarillo * 0.9f, new Vector3(0f, y - 0.12f, z), new Vector3(1.05f, 0.24f, 0.56f), default, 0.08f);
                        c.Caja(Hueso.Puesto, Goma, new Vector3(0f, y - 0.13f, z), new Vector3(1.07f, 0.05f, 0.58f));
                        for (int i = -1; i <= 1; i += 2) Rueda(c, Hueso.Puesto, new Vector3(i * 0.5f, 0.18f, z), 0.18f);
                        for (int i = 0; i < 5; i++) c.Esfera(Hueso.Puesto, Blanco, new Vector3(-0.35f + i * 0.13f, y + 0.005f, z + (i % 2) * 0.12f - 0.02f), 0.045f, new Vector3(1f, 0.5f, 1f), 6);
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
                case "apretar_motor":
                    {
                        // 0..2.8 aprieta a tirones, 2.8..4 se seca la frente
                        float seca = Pose.Rampa(t, 2.3f, 3f) - Pose.Rampa(t, 3.2f, 4f);
                        float tiron = Pose.Vaiven(t, 0.8f);
                        p.bajar = 0.08f; p.pieI = new Vector3(-0.04f, 0f, 0.07f); p.pieD = new Vector3(0.03f, 0f, -0.06f);
                        p.inclinar = Mathf.Lerp(30f + 7f * tiron, 2f, seca); p.cabezaX = Mathf.Lerp(16f, -10f, seca); p.girar = Mathf.Lerp(8f * tiron, -6f, seca);
                        var motor = new Vector3(0.03f + 0.1f * tiron, 0.52f - 0.03f * tiron, 0.29f);
                        p.ManoD(motor.x, motor.y, motor.z);
                        var frente = new Vector3(-0.03f + 0.05f * Pose.Onda(t, 0.8f), (c.AltoHombro + c.LCuello + c.HCabeza * 0.75f) / H, 0.11f);
                        var i = Vector3.Lerp(new Vector3(-0.17f, 0.46f, 0.25f), frente, seca) + Vector3.forward * 0.1f * Mathf.Sin(seca * Mathf.PI);
                        p.ManoI(i.x, i.y, i.z); p.poloI = new Vector3(-1f, -0.3f, 0f);
                        p.objetoEnManoD = true; p.objeto = true; p.objetoPos = Vector3.zero; p.objetoGiro = new Vector3(38f - 50f * seca, -30f + 60f * tiron, 0f);
                        break;
                    }
                case "rodar_cubierta":
                    {
                        float R = RadioCubierta(c), yc = CentroCubierta(c);
                        float avance = Pose.Onda(t, 4f);
                        float z = 0.27f * H + 0.11f * avance;
                        var giro = Quaternion.Euler(0.11f * avance / R * Mathf.Rad2Deg, 0f, 0f);
                        var centro = new Vector3(0f, R, z);
                        var origen = centro - giro * new Vector3(0f, yc, 0f);
                        p.Objeto(origen / H, giro.eulerAngles);
                        // palmea la banda de rodamiento, una mano y la otra
                        float golpe = Pose.Vaiven(t, 1f), otro = Pose.Vaiven(t, 1f, 0.5f);
                        float arriba = (centro.y + R) / H, zc = z / H;
                        p.bajar = 0.06f + 0.06f * Pose.Vaiven(t, 2f); p.pieI.z = 0.05f * avance; p.pieD.z = -0.04f;
                        p.inclinar = 17f + 11f * avance; p.ladear = 9f * Pose.Onda(t, 2f); p.cabezaY = 22f * Pose.Onda(t, 4f, 0.25f); p.cabezaX = 14f;
                        p.ManoI(-0.07f, arriba + 0.09f * golpe, zc - 0.07f); p.ManoD(0.07f, arriba + 0.09f * otro, zc - 0.07f);
                        break;
                    }
                case "manejar_colectivo":
                    {
                        float doblar = 55f * Pose.Onda(t, 4f) + 8f * Pose.Onda(t, 1.333f);
                        float bocina = Pose.Rampa(t, 2.4f, 2.8f) - Pose.Rampa(t, 3.4f, 3.8f);
                        p.Sentado(0.45f, 0.19f);
                        p.pieD.z += 0.03f * Pose.Vaiven(t, 1f); p.pieD.y = 0.025f * Pose.Vaiven(t, 1f);
                        p.inclinar = 5f + 9f * bocina; p.girar = 0.18f * doblar; p.cabezaY = 30f * Pose.Onda(t, 2f); p.cabezaX = -3f;
                        var inc = Quaternion.Euler(-40f, 0f, 0f);
                        var rot = inc * Quaternion.Euler(0f, doblar, 0f) * Quaternion.Inverse(inc);
                        var pos = new Vector3(0f, 0.5f, 0.23f);
                        p.Objeto(pos, rot.eulerAngles);
                        p.agarraI = true;
                        var aro = pos + rot * c.AgarreD / H;
                        var centro = pos + new Vector3(0f, 0.03f + 0.025f * Pose.Vaiven(t, 0.5f), -0.01f);
                        var d = Vector3.Lerp(aro, centro, bocina);
                        p.ManoD(d.x, d.y, d.z);
                        p.poloI = new Vector3(-1f, -0.7f, 0f); p.poloD = new Vector3(1f, -0.7f, 0f);
                        break;
                    }
                case "estibar_valijas":
                    {
                        // levanta del piso a la derecha, sube por arriba y deja sobre el carro a la izquierda
                        float k = Pose.Rampa(t, 0.4f, 1.7f) - Pose.Rampa(t, 2.4f, 3.7f);
                        float arco = Mathf.Sin(k * Mathf.PI);
                        var pos = Vector3.Lerp(new Vector3(0.17f, 0.35f, 0.21f), new Vector3(-0.25f, 0.56f, 0.17f), k) + Vector3.up * 0.14f * arco;
                        float g = Mathf.Lerp(25f, -45f, k);
                        p.Objeto(pos, new Vector3(0f, 90f + g, 0f));
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-1f, -0.5f, -0.3f); p.poloD = new Vector3(1f, -0.5f, -0.3f);
                        p.bajar = 0.27f * (1f - k) * (1f - 0.4f * arco) + 0.03f;
                        p.inclinar = 27f * (1f - k) + 2f; p.girar = g * 0.7f; p.cabezaY = g * 0.25f; p.cabezaX = 12f * (1f - k);
                        p.pieI = new Vector3(-0.05f, 0f, 0.02f); p.pieD = new Vector3(0.05f, 0f, 0f);
                        break;
                    }
                case "centrar_rueda":
                    {
                        const float yaw = -55f;
                        var pos = new Vector3(0f, 0.52f, 0.25f);
                        p.Objeto(pos, (Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(t * 180f, 0f, 0f)).eulerAngles);
                        float r = 0.27f / H;
                        // la izquierda da el envion (cada 2 s) y la derecha ajusta los rayos con la llave
                        float u = Pose.Ciclo(t, 2f);
                        float envion = Pose.Rampa(u, 0f, 0.25f) - Pose.Rampa(u, 0.35f, 1f);
                        p.ManoI(-r * 0.75f - 0.02f, pos.y + r * 0.7f - 0.11f * envion, pos.z - 0.06f + 0.05f * envion);
                        p.ManoD(r * 0.6f, pos.y - r * 0.35f + 0.02f * Pose.Onda(t, 0.5f), pos.z - 0.05f);
                        p.bajar = 0.09f; p.inclinar = 15f + 6f * Pose.Onda(t, 4f); p.ladear = 8f * Pose.Onda(t, 4f, 0.25f);
                        p.cabezaX = 14f; p.cabezaY = 10f * Pose.Onda(t, 2f);
                        p.poloI = new Vector3(-1f, -0.4f, 0f); p.poloD = new Vector3(1f, -0.4f, 0f);
                        break;
                    }
                case "dar_salida_tren":
                    {
                        // 0..1.4 silbato, 1.4..4 banderin arriba revoleando
                        float silbato = Pose.Rampa(t, 0f, 0.7f) - Pose.Rampa(t, 1.3f, 2f);
                        float sube = Pose.Rampa(t, 1.3f, 2f) - Pose.Rampa(t, 3.3f, 4f);
                        float boca = (c.AltoHombro + c.LCuello + c.HCabeza * 0.3f) / H;
                        var i = Vector3.Lerp(new Vector3(-0.15f, 0.47f, 0.05f), new Vector3(-0.025f, boca, 0.11f), silbato);
                        i += Vector3.forward * 0.1f * Mathf.Sin(silbato * Mathf.PI);
                        p.ManoI(i.x, i.y, i.z); p.poloI = new Vector3(-1f, -0.6f, 0f);
                        var d = Vector3.Lerp(new Vector3(0.18f, 0.5f, 0.12f), new Vector3(0.22f + 0.07f * Pose.Onda(t, 0.8f) * sube, 0.98f, 0.08f), sube);
                        p.ManoD(d.x, d.y, d.z); p.poloD = new Vector3(1f, -0.3f, 0f);
                        p.objetoEnManoD = true; p.objeto = true; p.objetoPos = Vector3.zero; p.objetoGiro = new Vector3(0f, 0f, 20f * Pose.Onda(t, 0.8f) * sube);
                        p.inclinar = 6f * silbato - 5f * sube; p.girar = 22f * sube - 15f * silbato; p.cabezaY = -30f * silbato + 25f * sube; p.cabezaX = -8f * sube;
                        break;
                    }
                case "entregar_pedido":
                    {
                        // mira el celular, toca el timbre dos veces y saluda
                        float timbre = Pose.Rampa(t, 1f, 1.8f) - Pose.Rampa(t, 2.6f, 3.4f);
                        var celu = new Vector3(0.06f, 0.67f, 0.17f);
                        p.ManoD(celu.x, celu.y + 0.012f * Pose.Onda(t, 0.5f), celu.z); p.poloD = new Vector3(1f, -1f, 0f);
                        float dedo = 0.05f * Pose.Vaiven(t, 0.5f);
                        var i = Vector3.Lerp(new Vector3(-0.15f, 0.48f, 0.04f), new Vector3(-0.25f - dedo, 0.64f, 0.17f), timbre) + Vector3.forward * 0.09f * Mathf.Sin(timbre * Mathf.PI);
                        p.ManoI(i.x, i.y, i.z); p.poloI = new Vector3(-0.5f, -1f, -0.3f);
                        p.girar = -28f * timbre; p.caderaGiro = -14f * timbre; p.ladear = -6f * timbre;
                        p.cabezaX = 22f * (1f - timbre); p.cabezaY = -22f * timbre;
                        p.inclinar = 6f + 3f * Pose.Onda(t, 1f);
                        p.pieD = new Vector3(0.02f, 0.03f * Pose.Vaiven(t, 1f) * (1f - timbre), 0.03f);
                        break;
                    }
                case "lustrar_capot":
                    {
                        // tres segundos de circulos grandes y uno mojando el trapo en el balde del costado
                        float moja = Pose.Rampa(t, 2.6f, 3.2f) - Pose.Rampa(t, 3.4f, 4f);
                        float a = t * Mathf.PI * 2f / 1.333f;
                        var capot = new Vector3(-0.03f + 0.13f * Mathf.Cos(a), 0.455f, 0.25f + 0.07f * Mathf.Sin(a));
                        var balde = new Vector3(-0.26f, 0.57f, 0.3f);
                        var i = Vector3.Lerp(capot, balde, moja) + Vector3.up * 0.07f * Mathf.Sin(moja * Mathf.PI);
                        p.ManoI(i.x, i.y, i.z); p.poloI = new Vector3(-1f, 0f, -0.4f);
                        p.ManoD(0.19f, 0.445f, 0.2f);
                        p.bajar = 0.07f; p.inclinar = 27f + 7f * Mathf.Sin(a) * (1f - moja);
                        p.ladear = -12f * moja + 7f * Mathf.Cos(a) * (1f - moja); p.girar = -20f * moja + 9f * Mathf.Cos(a) * (1f - moja);
                        p.cabezaX = 8f; p.cabezaY = -18f * moja;
                        p.Objeto(new Vector3(-0.28f, 0.4f + 0.292f / H, 0.36f), Vector3.zero);
                        break;
                    }
            }
        }
    }
}
