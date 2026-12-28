using UnityEngine;

namespace SP.Vida.Gente
{
    // Comerciantes y feria.
    [FamiliaVida("comerciantes", "civiles")]
    public sealed class Familia_Comerciantes : FamiliaCivil
    {
        static readonly Color Metal = new Color(0.62f, 0.65f, 0.7f), Negro = new Color(0.08f, 0.08f, 0.09f), Blanco = new Color(0.93f, 0.93f, 0.9f),
            Rojo = new Color(0.8f, 0.12f, 0.08f), Verde = new Color(0.25f, 0.6f, 0.2f), Amarillo = new Color(0.95f, 0.8f, 0.15f), Madera = new Color(0.5f, 0.33f, 0.18f),
            Barro = new Color(0.66f, 0.36f, 0.22f), Pan = new Color(0.85f, 0.6f, 0.28f), Carne = new Color(0.65f, 0.16f, 0.14f), Brasa = new Color(1f, 0.45f, 0.05f);

        public override void Vestir(CuerpoCivil c)
        {
            float H = c.H, palma = -c.LMano * 0.5f;
            switch (c.Ficha.Objeto)
            {
                case "cajon":
                    c.Caja(Hueso.Objeto, Madera, new Vector3(0f, -0.07f, 0f), new Vector3(0.44f, 0.03f, 0.28f));
                    for (int i = -1; i <= 1; i += 2)
                    {
                        c.Caja(Hueso.Objeto, Madera, new Vector3(i * 0.215f, -0.01f, 0f), new Vector3(0.025f, 0.12f, 0.28f));
                        c.Caja(Hueso.Objeto, Madera * 0.85f, new Vector3(0f, -0.02f, i * 0.13f), new Vector3(0.44f, 0.08f, 0.02f));
                    }
                    for (int i = 0; i < 6; i++)
                        c.Esfera(Hueso.Objeto, i < 2 ? Rojo : i < 4 ? Verde : Amarillo, new Vector3(-0.13f + (i % 3) * 0.13f, 0.005f, i % 2 == 0 ? -0.055f : 0.06f), 0.058f, null, 7);
                    c.AgarreI = new Vector3(-0.22f, -0.02f, 0f); c.AgarreD = new Vector3(0.22f, -0.02f, 0f);
                    // mostrador con toldo rayado
                    c.Caja(Hueso.Puesto, Madera, new Vector3(0.12f, H * 0.45f, 0.55f), new Vector3(0.6f, 0.05f, 0.36f));
                    for (int i = -1; i <= 1; i += 2)
                    {
                        c.Caja(Hueso.Puesto, Madera * 0.8f, new Vector3(0.12f + i * 0.26f, H * 0.22f, 0.55f), new Vector3(0.05f, H * 0.44f, 0.34f));
                        c.Barra(Hueso.Puesto, Madera, new Vector3(i * 0.55f, 0f, 0.75f), new Vector3(i * 0.55f, H * 1.12f, 0.75f), 0.022f);
                    }
                    for (int i = 0; i < 5; i++) c.Caja(Hueso.Puesto, i % 2 == 0 ? Verde : Blanco, new Vector3(-0.48f + i * 0.24f, H * 1.14f, 0.7f), new Vector3(0.24f, 0.025f, 0.34f), new Vector3(-14f, 0f, 0f));
                    for (int i = 0; i < 2; i++)
                    {
                        c.Caja(Hueso.Puesto, i == 0 ? Madera : Madera * 0.85f, new Vector3(-0.6f, 0.11f + i * 0.21f, 0.12f), new Vector3(0.36f, 0.19f, 0.28f));
                        c.Esfera(Hueso.Puesto, i == 0 ? Verde : Rojo, new Vector3(-0.66f + i * 0.1f, 0.44f, 0.12f), 0.055f, null, 7);
                    }
                    break;
                case "cuchilla":
                    c.Cilindro(Hueso.Objeto, Madera, new Vector3(0f, 0f, 0.01f), 0.022f, 0.14f, new Vector3(90f, 0f, 0f));
                    c.Caja(Hueso.Objeto, Metal, new Vector3(0f, -0.04f, 0.18f), new Vector3(0.014f, 0.15f, 0.21f));
                    c.Caja(Hueso.Columna1, Carne, new Vector3(c.AnchoTorso * 0.14f, c.LTorso * 0.3f, c.ProfTorso * 0.54f), new Vector3(0.07f, 0.09f, 0.008f), new Vector3(0f, 0f, 25f));
                    // tajo con carne y ganchera con chorizos
                    c.Cilindro(Hueso.Puesto, Madera, new Vector3(0f, H * 0.23f, 0.46f), 0.22f, H * 0.46f, default, 10);
                    c.Capsula(Hueso.Puesto, Carne, new Vector3(-0.08f, H * 0.49f, 0.44f), 0.065f, 0.3f, new Vector3(0f, 0f, 90f));
                    for (int i = 0; i < 3; i++) c.Barra(Hueso.Puesto, Blanco, new Vector3(-0.17f + i * 0.08f, H * 0.5f, 0.38f), new Vector3(-0.17f + i * 0.08f, H * 0.5f, 0.52f), 0.012f);
                    for (int i = -1; i <= 1; i += 2) c.Barra(Hueso.Puesto, Negro, new Vector3(i * 0.7f, 0f, 0.6f), new Vector3(i * 0.7f, H * 0.98f, 0.6f), 0.022f);
                    c.Barra(Hueso.Puesto, Negro, new Vector3(-0.7f, H * 0.98f, 0.6f), new Vector3(0.7f, H * 0.98f, 0.6f), 0.018f);
                    for (int i = 0; i < 4; i++) c.Capsula(Hueso.Puesto, Carne * 0.8f, new Vector3(-0.62f + i * 0.13f, H * 0.83f, 0.6f), 0.04f, 0.26f);
                    break;
                case "pala_pan":
                    {
                        float abajo = -(c.LPierna + 0.1f * H) + 0.03f;
                        c.Barra(Hueso.Objeto, Madera, new Vector3(0f, Mathf.Max(abajo, -0.3f), 0f), new Vector3(0f, 0.62f, 0f), 0.018f);
                        c.Caja(Hueso.Objeto, Madera * 1.2f, new Vector3(0f, 0.74f, 0f), new Vector3(0.24f, 0.27f, 0.025f), default, 0.008f);
                        c.Capsula(Hueso.Objeto, Pan, new Vector3(0f, 0.75f, 0.05f), 0.055f, 0.2f, new Vector3(0f, 0f, 90f));
                        c.AgarreD = Vector3.zero; c.AgarreI = new Vector3(0f, 0.18f, 0f);
                        // horno de barro y mesa con panes
                        c.Caja(Hueso.Puesto, Barro * 0.7f, new Vector3(0f, H * 0.19f, 1.32f), new Vector3(0.62f, H * 0.38f, 0.56f));
                        c.Esfera(Hueso.Puesto, Barro, new Vector3(0f, H * 0.38f, 1.32f), 0.31f, new Vector3(1f, 1.05f, 0.9f), 10);
                        c.Caja(Hueso.Puesto, Negro, new Vector3(0f, H * 0.47f, 1.04f), new Vector3(0.3f, 0.18f, 0.05f));
                        c.Caja(Hueso.Puesto, Brasa, new Vector3(0f, H * 0.42f, 1.01f), new Vector3(0.24f, 0.05f, 0.02f));
                        c.Cilindro(Hueso.Puesto, Barro * 0.8f, new Vector3(0f, H * 0.38f + 0.37f, 1.38f), 0.06f, 0.2f);
                        c.Caja(Hueso.Puesto, Madera, new Vector3(-0.6f, H * 0.42f, 0.35f), new Vector3(0.36f, 0.04f, 0.5f));
                        c.Cilindro(Hueso.Puesto, Madera, new Vector3(-0.6f, H * 0.21f, 0.35f), 0.04f, H * 0.42f);
                        for (int i = 0; i < 3; i++) c.Capsula(Hueso.Puesto, Pan, new Vector3(-0.6f, H * 0.42f + 0.06f, 0.2f + i * 0.14f), 0.05f, 0.24f, new Vector3(0f, 0f, 90f));
                        break;
                    }
                case "canasto_flores":
                    {
                        Color[] flor = { Rojo, Amarillo, Blanco, new Color(0.55f, 0.3f, 0.85f), Brasa };
                        c.Cono(Hueso.Objeto, Madera, new Vector3(0.05f, -0.05f, 0f), 0.09f, 0.14f, 0.15f);
                        c.Aro(Hueso.Objeto, Madera * 0.8f, new Vector3(0.05f, 0.03f, 0f), 0.14f, 0.018f);
                        for (int i = 0; i < 5; i++)
                        {
                            float a = i * 1.257f;
                            var punta = new Vector3(0.05f + Mathf.Cos(a) * 0.1f, 0.16f + (i % 2) * 0.05f, Mathf.Sin(a) * 0.1f);
                            c.Barra(Hueso.Objeto, Verde, new Vector3(0.05f, 0f, 0f), punta, 0.008f);
                            c.Esfera(Hueso.Objeto, flor[i], punta, 0.045f, null, 7);
                        }
                        // la flor que ofrece, en la mano izquierda
                        c.Barra(Hueso.ManoI, Verde, new Vector3(0f, palma, -0.03f), new Vector3(0f, palma, 0.2f), 0.008f);
                        c.Esfera(Hueso.ManoI, Rojo, new Vector3(0f, palma, 0.22f), 0.055f, null, 8);
                        c.Esfera(Hueso.ManoI, Amarillo, new Vector3(0f, palma - 0.01f, 0.26f), 0.024f, null, 6);
                        // tarima con baldes de flores
                        c.Caja(Hueso.Puesto, Madera, new Vector3(0.1f, 0.06f, -0.45f), new Vector3(0.8f, 0.12f, 0.3f));
                        for (int i = 0; i < 3; i++)
                        {
                            float x = -0.18f + i * 0.28f;
                            c.Cono(Hueso.Puesto, Metal, new Vector3(x, 0.24f, -0.45f), 0.07f, 0.1f, 0.24f);
                            c.Esfera(Hueso.Puesto, Verde, new Vector3(x, 0.4f, -0.45f), 0.09f, null, 7);
                            c.Esfera(Hueso.Puesto, flor[i], new Vector3(x, 0.5f, -0.45f), 0.07f, null, 7);
                        }
                        break;
                    }
                case "bandeja":
                    {
                        float y = -c.LTorso * 0.3f;
                        c.Caja(Hueso.Objeto, Madera, new Vector3(0f, y, 0.13f), new Vector3(0.54f, 0.035f, 0.26f));
                        c.Caja(Hueso.Objeto, Rojo, new Vector3(0f, y - 0.05f, 0.262f), new Vector3(0.54f, 0.09f, 0.012f));
                        for (int i = 0; i < 4; i++) c.Cilindro(Hueso.Objeto, i % 2 == 0 ? Amarillo : Blanco, new Vector3(-0.19f + i * 0.09f, y + 0.07f, 0.17f), 0.03f, 0.11f);
                        c.Caja(Hueso.Objeto, Verde, new Vector3(0.19f, y + 0.04f, 0.1f), new Vector3(0.1f, 0.05f, 0.14f));
                        for (int i = -1; i <= 1; i += 2) c.Barra(Hueso.Objeto, Negro, new Vector3(i * 0.24f, y, 0.02f), new Vector3(i * c.AnchoTorso * 0.34f, c.LTorso * 0.4f, -0.03f), 0.011f);
                        // muestra que agita en la mano izquierda
                        c.Caja(Hueso.ManoI, Brasa, new Vector3(0f, palma, 0.09f), new Vector3(0.035f, 0.07f, 0.17f), default, 0.01f);
                        // manta con mercaderia en el piso
                        c.Caja(Hueso.Puesto, Rojo * 0.7f, new Vector3(-0.55f, 0.01f, 0.2f), new Vector3(0.55f, 0.015f, 0.8f));
                        for (int i = 0; i < 4; i++) c.Caja(Hueso.Puesto, i % 2 == 0 ? Amarillo : Metal, new Vector3(-0.66f + (i % 2) * 0.22f, 0.07f, -0.04f + i * 0.17f), new Vector3(0.13f, 0.11f, 0.13f));
                        break;
                    }
                case "rueda_afilar":
                    {
                        // origen = manijas; la rueda grande apoya en el piso
                        float piso = -(c.LPierna + 0.02f * H), r = 0.27f, z = 0.34f;
                        c.Aro(Hueso.Objeto, Madera, new Vector3(0f, piso + r, z), r, 0.035f, new Vector3(0f, 0f, 90f));
                        for (int i = 0; i < 3; i++)
                        {
                            var v = Quaternion.Euler(i * 60f, 0f, 0f) * Vector3.up * r;
                            c.Barra(Hueso.Objeto, Madera, new Vector3(0f, piso + r, z) - v, new Vector3(0f, piso + r, z) + v, 0.014f);
                        }
                        c.Cilindro(Hueso.Objeto, new Color(0.55f, 0.55f, 0.52f), new Vector3(0f, -0.04f, 0.1f), 0.11f, 0.06f, new Vector3(0f, 0f, 90f), 14);
                        for (int i = -1; i <= 1; i += 2)
                        {
                            c.Barra(Hueso.Objeto, Madera, new Vector3(i * 0.17f, 0f, 0f), new Vector3(i * 0.06f, piso + r, z), 0.02f);
                            c.Barra(Hueso.Objeto, Madera, new Vector3(i * 0.06f, piso + r, z), new Vector3(i * 0.06f, -0.04f, 0.1f), 0.018f);
                            c.Barra(Hueso.Objeto, Madera, new Vector3(i * 0.15f, -0.02f, 0.03f), new Vector3(i * 0.18f, piso + 0.01f, 0.05f), 0.018f);
                        }
                        c.AgarreI = new Vector3(-0.17f, 0f, 0f); c.AgarreD = new Vector3(0.17f, 0f, 0f);
                        c.Caja(Hueso.ManoD, Metal, new Vector3(-0.08f, palma, 0.02f), new Vector3(0.15f, 0.012f, 0.045f));
                        c.Caja(Hueso.ManoD, Negro, new Vector3(0.02f, palma, 0.02f), new Vector3(0.08f, 0.028f, 0.035f));
                        for (int i = 0; i < 4; i++) c.Esfera(Hueso.Puesto, i % 2 == 0 ? Amarillo : Brasa, new Vector3(0.03f * i - 0.04f, H * 0.56f + 0.035f * i, 0.46f + 0.05f * i), 0.014f, null, 5);
                        break;
                    }
                case "globos":
                    {
                        Color[] globo = { Rojo, Amarillo, new Color(0.1f, 0.4f, 0.9f), Verde, new Color(0.95f, 0.4f, 0.7f), Brasa, new Color(0.55f, 0.2f, 0.8f) };
                        for (int i = 0; i < 7; i++)
                        {
                            float a = i * 1.047f, rad = i == 6 ? 0f : 0.2f;
                            var p = new Vector3(Mathf.Cos(a) * rad + 0.08f, i == 6 ? 0.94f : 0.68f + (i % 2) * 0.11f, Mathf.Sin(a) * rad);
                            c.Barra(Hueso.Objeto, Blanco, Vector3.zero, p, 0.004f, 4);
                            c.Esfera(Hueso.Objeto, globo[i], p, 0.12f, new Vector3(1f, 1.2f, 1f), 8);
                        }
                        // carrito con el tubo de gas
                        c.Cilindro(Hueso.Puesto, Metal, new Vector3(-0.6f, 0.4f, -0.1f), 0.11f, 0.72f, default, 10);
                        c.Esfera(Hueso.Puesto, Metal, new Vector3(-0.6f, 0.77f, -0.1f), 0.11f, new Vector3(1f, 0.7f, 1f), 8);
                        c.Cilindro(Hueso.Puesto, Negro, new Vector3(-0.6f, 0.89f, -0.1f), 0.03f, 0.1f);
                        for (int i = -1; i <= 1; i += 2) c.Cilindro(Hueso.Puesto, Negro, new Vector3(-0.6f + i * 0.14f, 0.07f, -0.1f), 0.07f, 0.04f, new Vector3(0f, 0f, 90f));
                        break;
                    }
                case "barril_agua":
                    c.Cilindro(Hueso.Objeto, Madera, new Vector3(0f, 0f, -0.16f), 0.16f, 0.46f, default, 12);
                    for (int i = -1; i <= 1; i += 2)
                    {
                        c.Cilindro(Hueso.Objeto, Negro, new Vector3(0f, i * 0.15f, -0.16f), 0.168f, 0.035f, default, 12);
                        c.Barra(Hueso.Objeto, Negro, new Vector3(i * 0.11f, 0.18f, -0.05f), new Vector3(i * 0.12f, 0.17f, c.ProfTorso + 0.05f), 0.014f);
                    }
                    c.Cilindro(Hueso.Objeto, c.Detalle, new Vector3(0f, 0.26f, -0.16f), 0.07f, 0.07f, default, 10);
                    c.Barra(Hueso.Objeto, Metal, new Vector3(-0.1f, -0.19f, -0.14f), new Vector3(-0.27f, -0.21f, -0.02f), 0.016f);
                    c.Cilindro(Hueso.ManoD, Metal, new Vector3(0f, palma, 0.06f), 0.042f, 0.1f, new Vector3(90f, 0f, 0f), 10);
                    // banco con tinaja y jarros
                    c.Caja(Hueso.Puesto, Madera, new Vector3(0.6f, 0.34f, 0.25f), new Vector3(0.36f, 0.04f, 0.6f));
                    c.Caja(Hueso.Puesto, Madera * 0.8f, new Vector3(0.6f, 0.17f, 0.25f), new Vector3(0.3f, 0.32f, 0.06f));
                    c.Cono(Hueso.Puesto, Barro, new Vector3(0.6f, 0.5f, 0.38f), 0.09f, 0.14f, 0.28f);
                    for (int i = 0; i < 3; i++) c.Cilindro(Hueso.Puesto, Metal, new Vector3(0.6f, 0.41f, -0.01f + i * 0.1f), 0.035f, 0.09f);
                    break;
            }
        }

        public override void Rutina(CuerpoCivil c, Pose p, float t)
        {
            float H = c.H;
            p.puesto = true;
            switch (c.Ficha.Rutina)
            {
                case "descargar_cajon":
                    {
                        // levanta el cajon abajo a la izquierda, lo gira y lo deja en el mostrador
                        float k = Pose.Rampa(Pose.Vaiven(t, 4f), 0.12f, 0.88f), g = Mathf.Lerp(-78f, 0f, k);
                        p.girar = g * 0.8f; p.caderaGiro = g * 0.25f; p.inclinar = Mathf.Lerp(30f, 8f, k); p.bajar = Mathf.Lerp(0.2f, 0.02f, k);
                        p.cabezaX = Mathf.Lerp(20f, -4f, k); p.cabezaY = 18f * Pose.Onda(t, 4f);
                        var pos = Quaternion.Euler(0f, g, 0f) * new Vector3(0f, 0f, Mathf.Lerp(0.23f, 0.25f, k));
                        pos.y = Mathf.Lerp(0.45f, 0.54f, k) + 0.07f * Mathf.Sin(k * Mathf.PI);
                        p.Objeto(pos, new Vector3(0f, g, 0f));
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-1f, -0.5f, -0.5f); p.poloD = new Vector3(1f, -0.5f, -0.5f);
                        break;
                    }
                case "hachar_costillar":
                    {
                        // sube despacio, golpea seco y espera
                        float u = Pose.Ciclo(t, 1.333333f), k = u < 0.55f ? Pose.Rampa(u, 0.05f, 0.55f) : 1f - Pose.Rampa(u, 0.6f, 0.92f);
                        p.inclinar = Mathf.Lerp(20f, -3f, k); p.girar = 14f * k; p.cabezaX = Mathf.Lerp(20f, 6f, k); p.bajar = 0.08f * (1f - k);
                        p.pieI = new Vector3(-0.04f, 0f, 0.07f); p.pieD = new Vector3(0.04f, 0f, -0.05f);
                        p.ManoD(Mathf.Lerp(0.07f, 0.23f, k), Mathf.Lerp(0.54f, 0.86f, k), Mathf.Lerp(0.25f, 0.07f, k));
                        p.poloD = new Vector3(1f, -0.3f, -0.6f);
                        p.ManoI(-0.11f, 0.52f, 0.24f);
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero; p.objetoGiro = new Vector3(Mathf.Lerp(12f, -55f, k), 0f, 0f);
                        break;
                    }
                case "hornear_pan":
                    {
                        float k = Pose.Rampa(Pose.Vaiven(t, 4f, 0.25f), 0.08f, 0.92f);
                        p.inclinar = 4f + 20f * k; p.bajar = 0.04f + 0.1f * k; p.cabezaX = 4f + 8f * k; p.cabezaY = 20f * (1f - k) * Pose.Onda(t, 2f);
                        p.pieI = new Vector3(0f, 0.04f * Mathf.Sin(k * Mathf.PI), 0.02f + 0.13f * k); p.pieD = new Vector3(0f, 0f, -0.08f);
                        p.Objeto(new Vector3(0.07f, 0.52f + 0.03f * k, -0.01f + 0.16f * k), new Vector3(90f - 8f * (1f - k), -6f, 0f));
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-1f, -0.8f, 0f); p.poloD = new Vector3(1f, -0.4f, -1f);
                        break;
                    }
                case "ofrecer_flor":
                    {
                        // huele la flor y la ofrece con una reverencia
                        float k = Pose.Rampa(Pose.Vaiven(t, 4f), 0.15f, 0.85f);
                        var nariz = new Vector3(-0.03f, (c.AltoHombro + c.LCuello + c.HCabeza * 0.2f) / H, 0.14f);
                        var ofrece = new Vector3(-0.3f, 0.66f, 0.24f);
                        var m = Vector3.Lerp(nariz, ofrece, k);
                        p.ManoI(m.x, m.y, m.z); p.poloI = new Vector3(-1f, -1f, 0f);
                        p.girar = -28f * k; p.ladear = 9f * Pose.Onda(t, 2f); p.cabezaY = -14f * k + 10f * Pose.Onda(t, 1f); p.cabezaX = 10f * (1f - k);
                        p.bajar = 0.12f * k; p.pieD = new Vector3(-0.03f * k, 0.02f * Mathf.Sin(k * Mathf.PI), -0.1f * k);
                        break;
                    }
                case "vocear_ofertas":
                    {
                        float s = Pose.Onda(t, 2f);
                        p.girar = 30f * Pose.Onda(t, 4f); p.cabezaY = 18f * Pose.Onda(t, 4f); p.cabezaX = -12f + 5f * Pose.Onda(t, 1f);
                        p.caderaX = 0.035f * s; p.ladear = 4f * s;
                        p.pieI = new Vector3(0f, 0.06f * Mathf.Max(0f, -s), 0f); p.pieD = new Vector3(0f, 0.06f * Mathf.Max(0f, s), 0f);
                        float boca = (c.AltoHombro + c.LCuello + c.HCabeza * 0.25f) / H;
                        p.ManoD(0.075f + 0.02f * s, boca, 0.11f); p.poloD = new Vector3(1f, -0.6f, 0f);
                        p.ManoI(-0.25f - 0.07f * Pose.Onda(t, 1f), 0.93f + 0.04f * Pose.Onda(t, 0.5f), 0.08f); p.poloI = new Vector3(-1f, -0.4f, 0f);
                        break;
                    }
                case "afilar_cuchillo":
                    {
                        float pedal = Pose.Vaiven(t, 0.8f), s = Pose.Onda(t, 2f);
                        p.inclinar = 14f + 4f * pedal; p.cabezaX = 18f; p.cabezaY = 14f * Pose.Onda(t, 4f); p.girar = 9f * s;
                        p.pieD = new Vector3(0.02f, 0.11f * pedal, 0.11f); p.pieI = new Vector3(-0.02f, 0f, -0.05f);
                        p.Objeto(new Vector3(0f, c.LPierna / H + 0.02f, 0.17f), Vector3.zero);
                        p.ManoI(-0.06f + 0.07f * s, 0.55f + 0.012f * pedal, 0.23f);
                        p.ManoD(0.09f + 0.07f * s, 0.55f + 0.012f * pedal, 0.23f);
                        break;
                    }
                case "ofrecer_globos":
                    {
                        float a = t * Mathf.PI * 2f, s = Pose.Onda(t, 4f);
                        p.caderaX = 0.05f * s; p.ladear = -8f * s; p.cabezaY = 16f * s; p.cabezaX = -8f;
                        p.bajar = 0.09f * Pose.Vaiven(t, 2f);
                        p.ManoD(0.2f + 0.04f * s, 0.58f + 0.08f * Pose.Vaiven(t, 2f, 0.3f), 0.12f); p.poloD = new Vector3(1f, -1f, 0f);
                        p.ManoI(-0.22f - 0.09f * Mathf.Sin(a), 0.91f + 0.025f * Mathf.Cos(a * 2f), 0.07f); p.poloI = new Vector3(-1f, -0.6f, 0f);
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero; p.objetoGiro = new Vector3(0f, 0f, -7f * s);
                        break;
                    }
                case "servir_agua":
                    {
                        // abre la canilla, se dobla para llenar y ofrece el jarro
                        float k = Pose.Rampa(Pose.Vaiven(t, 4f), 0.1f, 0.9f);
                        p.inclinar = 32f - 26f * k; p.bajar = 0.2f - 0.17f * k; p.cabezaX = 6f - 12f * k; p.girar = -16f + 34f * k; p.cabezaY = 10f * Pose.Onda(t, 2f);
                        p.pieI = new Vector3(-0.03f, 0f, 0.09f); p.pieD = new Vector3(0.03f, 0f, -0.07f);
                        var m = Vector3.Lerp(new Vector3(-0.05f, 0.38f, 0.24f), new Vector3(0.16f, 0.7f, 0.34f), k);
                        p.ManoD(m.x, m.y, m.z); p.poloD = new Vector3(1f, -0.5f, -0.3f);
                        p.ManoI(-0.21f, 0.47f + 0.02f * Pose.Onda(t, 1f), 0.02f); p.poloI = new Vector3(-1f, 0f, -0.6f);
                        break;
                    }
            }
        }
    }
}
