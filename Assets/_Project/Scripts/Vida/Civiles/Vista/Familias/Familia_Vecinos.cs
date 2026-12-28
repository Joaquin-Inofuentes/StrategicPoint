using UnityEngine;

namespace SP.Vida.Gente
{
    // Gente del barrio en la puerta de su casa.
    [FamiliaVida("vecinos", "civiles")]
    public sealed class Familia_Vecinos : FamiliaCivil
    {
        static readonly Color Metal = new Color(0.55f, 0.58f, 0.62f), Negro = new Color(0.08f, 0.08f, 0.09f), Blanco = new Color(0.93f, 0.93f, 0.9f),
            Madera = new Color(0.55f, 0.36f, 0.18f), Paja = new Color(0.82f, 0.64f, 0.24f), Barro = new Color(0.7f, 0.33f, 0.2f), Verde = new Color(0.2f, 0.52f, 0.22f),
            Rojo = new Color(0.82f, 0.14f, 0.1f), Agua = new Color(0.45f, 0.72f, 0.95f), Pelaje = new Color(0.62f, 0.4f, 0.2f), Vereda = new Color(0.62f, 0.45f, 0.4f);

        const float LargoEscoba = 0.74f;

        public override void Vestir(CuerpoCivil c)
        {
            float H = c.H;
            switch (c.Ficha.Objeto)
            {
                case "escoba":
                    // origen = mano de abajo; las cerdas tocan el piso a LargoEscoba
                    c.Barra(Hueso.Objeto, Madera, new Vector3(0f, 0.3f, 0f), new Vector3(0f, -LargoEscoba + 0.14f, 0f), 0.017f);
                    c.Caja(Hueso.Objeto, Rojo, new Vector3(0f, -LargoEscoba + 0.13f, 0f), new Vector3(0.24f, 0.04f, 0.07f));
                    c.Caja(Hueso.Objeto, Paja, new Vector3(0f, -LargoEscoba + 0.06f, 0f), new Vector3(0.3f, 0.11f, 0.06f), default, 0.01f);
                    c.AgarreI = new Vector3(0f, 0.22f, 0f); c.AgarreD = Vector3.zero;
                    for (int i = 0; i < 6; i++) c.Caja(Hueso.Puesto, i % 2 == 0 ? Vereda : Vereda * 0.85f, new Vector3(-0.5f + i * 0.2f, 0.004f, 0.55f), new Vector3(0.19f, 0.008f, 0.4f));
                    c.Caja(Hueso.Puesto, Paja * 0.7f, new Vector3(0.42f, 0.015f, 0.62f), new Vector3(0.09f, 0.02f, 0.07f), new Vector3(0f, 30f, 0f));
                    c.Caja(Hueso.Puesto, Verde, new Vector3(0.52f, 0.015f, 0.54f), new Vector3(0.06f, 0.012f, 0.05f), new Vector3(0f, -20f, 0f));
                    break;
                case "canasto":
                    c.Cono(Hueso.Objeto, Paja, Vector3.zero, 0.12f, 0.17f, 0.18f);
                    c.Aro(Hueso.Objeto, Madera, new Vector3(0f, 0.09f, 0f), 0.17f, 0.018f);
                    c.Esfera(Hueso.Objeto, Blanco, new Vector3(0.03f, 0.08f, 0f), 0.09f, new Vector3(1.2f, 0.6f, 1.2f), 8);
                    c.Esfera(Hueso.Objeto, Agua, new Vector3(-0.07f, 0.09f, 0.03f), 0.065f, new Vector3(1.1f, 0.7f, 1f), 8);
                    // tender: dos postes, la soga y la ropa colgada a los costados
                    for (int i = -1; i <= 1; i += 2) c.Cilindro(Hueso.Puesto, Madera, new Vector3(i * 0.85f, H * 0.5f, 0.36f), 0.03f, H);
                    c.Barra(Hueso.Puesto, Blanco, new Vector3(-0.85f, H * 0.98f, 0.36f), new Vector3(0.85f, H * 0.98f, 0.36f), 0.008f);
                    c.Caja(Hueso.Puesto, Agua, new Vector3(-0.54f, H * 0.82f, 0.36f), new Vector3(0.38f, H * 0.3f, 0.015f));
                    c.Caja(Hueso.Puesto, Rojo, new Vector3(0.52f, H * 0.88f, 0.36f), new Vector3(0.24f, H * 0.19f, 0.015f));
                    c.Caja(Hueso.Puesto, Blanco, new Vector3(0f, H * 0.9f, 0.37f), new Vector3(0.22f, H * 0.14f, 0.012f));
                    break;
                case "regadera":
                    // origen = manija de arriba
                    c.Cilindro(Hueso.Objeto, Verde, new Vector3(0f, -0.14f, 0f), 0.09f, 0.17f, default, 12);
                    c.Aro(Hueso.Objeto, Metal, new Vector3(0f, -0.04f, -0.02f), 0.055f, 0.012f, new Vector3(0f, 0f, 90f));
                    c.Barra(Hueso.Objeto, Verde, new Vector3(0f, -0.18f, 0.07f), new Vector3(0f, -0.06f, 0.27f), 0.018f);
                    c.Cono(Hueso.Objeto, Metal, new Vector3(0f, -0.05f, 0.29f), 0.02f, 0.045f, 0.05f, new Vector3(55f, 0f, 0f));
                    // macetas con malvones en hilera
                    for (int i = -1; i <= 1; i++)
                    {
                        var m = new Vector3(i * 0.36f, 0f, 0.68f - Mathf.Abs(i) * 0.12f);
                        c.Cono(Hueso.Puesto, Barro, m + Vector3.up * 0.09f, 0.07f, 0.11f, 0.18f);
                        c.Esfera(Hueso.Puesto, Verde, m + Vector3.up * 0.25f, 0.1f, new Vector3(1f, 0.8f, 1f), 8);
                        c.Esfera(Hueso.Puesto, i == 0 ? Rojo : new Color(0.95f, 0.45f, 0.6f), m + new Vector3(0.03f, 0.35f, -0.02f), 0.045f, null, 8);
                    }
                    for (int i = 0; i < 4; i++) c.Esfera(Hueso.Puesto, Agua, new Vector3(-0.03f + 0.02f * i, 0.46f - 0.035f * i, 0.54f + 0.035f * i), 0.012f, new Vector3(1f, 1.8f, 1f), 6);
                    break;
                case "perro":
                    {
                        // origen = mango de la correa (en la mano); el perro pisa a 'piso' y va a 0.5 m
                        float piso = -(c.LPierna - 0.02f * H);
                        var o = new Vector3(0.08f, piso, -0.52f);
                        c.Barra(Hueso.Objeto, Rojo, Vector3.zero, o + new Vector3(0f, 0.36f, -0.15f), 0.008f);
                        c.Capsula(Hueso.Objeto, Pelaje, o + new Vector3(0f, 0.25f, 0f), 0.095f, 0.42f, new Vector3(90f, 0f, 0f), 10);
                        c.Aro(Hueso.Objeto, Rojo, o + new Vector3(0f, 0.32f, -0.17f), 0.065f, 0.014f, new Vector3(-50f, 0f, 0f));
                        c.Esfera(Hueso.Objeto, Pelaje, o + new Vector3(0f, 0.38f, -0.23f), 0.085f);
                        c.Caja(Hueso.Objeto, Blanco, o + new Vector3(0f, 0.355f, -0.32f), new Vector3(0.065f, 0.055f, 0.09f), default, 0.015f);
                        c.Esfera(Hueso.Objeto, Negro, o + new Vector3(0f, 0.37f, -0.37f), 0.02f, null, 6);
                        for (int i = -1; i <= 1; i += 2)
                        {
                            c.Caja(Hueso.Objeto, Pelaje * 0.6f, o + new Vector3(i * 0.075f, 0.42f, -0.22f), new Vector3(0.03f, 0.11f, 0.065f), new Vector3(0f, 0f, i * 20f), 0.01f);
                            for (int j = -1; j <= 1; j += 2) c.Cilindro(Hueso.Objeto, Pelaje * 0.85f, o + new Vector3(i * 0.065f, 0.1f, j * 0.14f), 0.028f, 0.2f);
                        }
                        c.Barra(Hueso.Objeto, Pelaje, o + new Vector3(0f, 0.3f, 0.19f), o + new Vector3(0f, 0.47f, 0.29f), 0.022f);
                        c.Cilindro(Hueso.Puesto, Metal, new Vector3(0.75f, 0.35f, 0.55f), 0.045f, 0.7f);
                        c.Cilindro(Hueso.Puesto, Verde, new Vector3(0.75f, 0.72f, 0.55f), 0.07f, 0.06f);
                        break;
                    }
                case "mate":
                    {
                        c.Cono(Hueso.Objeto, Madera * 0.6f, Vector3.zero, 0.035f, 0.05f, 0.09f);
                        c.Aro(Hueso.Objeto, Metal, new Vector3(0f, 0.045f, 0f), 0.048f, 0.01f);
                        c.Barra(Hueso.Objeto, Metal, new Vector3(0f, 0.03f, 0f), new Vector3(0f, 0.12f, -0.07f), 0.007f);
                        // termo en la otra mano
                        float y = -c.LMano * 0.5f;
                        c.Cilindro(Hueso.ManoI, Rojo, new Vector3(0.02f, y, 0.02f), 0.052f, 0.27f, new Vector3(90f, 0f, 0f), 10);
                        c.Cilindro(Hueso.ManoI, Metal, new Vector3(0.02f, y, 0.175f), 0.035f, 0.05f, new Vector3(90f, 0f, 0f), 10);
                        // silla de paja en la puerta
                        float asiento = c.LPierna - 0.43f * (c.LPierna - c.AltoPie) - 0.05f * H;
                        c.Caja(Hueso.Puesto, Paja, new Vector3(0f, asiento, -0.07f), new Vector3(0.46f, 0.05f, 0.4f), default, 0.012f);
                        for (int i = -1; i <= 1; i += 2)
                        {
                            c.Cilindro(Hueso.Puesto, Madera, new Vector3(i * 0.2f, asiento * 0.5f, 0.1f), 0.025f, asiento);
                            c.Cilindro(Hueso.Puesto, Madera, new Vector3(i * 0.2f, (asiento + 0.45f) * 0.5f, -0.26f), 0.025f, asiento + 0.45f);
                        }
                        c.Caja(Hueso.Puesto, Madera, new Vector3(0f, asiento + 0.38f, -0.26f), new Vector3(0.42f, 0.12f, 0.03f));
                        break;
                    }
                case "pelota":
                    c.Esfera(Hueso.Objeto, Blanco, Vector3.zero, 0.11f, null, 12);
                    for (int i = -1; i <= 1; i += 2)
                    {
                        c.Esfera(Hueso.Objeto, Negro, new Vector3(i * 0.09f, 0.03f, 0f), 0.038f, null, 6);
                        c.Esfera(Hueso.Objeto, Negro, new Vector3(0f, -0.02f, i * 0.09f), 0.038f, null, 6);
                    }
                    // arco improvisado con dos ladrillos y el cordon de la vereda
                    for (int i = -1; i <= 1; i += 2) c.Caja(Hueso.Puesto, Barro, new Vector3(i * 0.55f, 0.07f, 0.55f), new Vector3(0.22f, 0.14f, 0.11f));
                    c.Caja(Hueso.Puesto, Metal, new Vector3(0f, 0.04f, 0.9f), new Vector3(1.4f, 0.08f, 0.12f));
                    break;
                case "felpudo":
                    // origen = borde del que se agarra; cuelga hacia -Z
                    c.Caja(Hueso.Objeto, c.Detalle, new Vector3(0f, 0f, -0.27f), new Vector3(0.44f, 0.035f, 0.54f), default, 0.008f);
                    c.Caja(Hueso.Objeto, Paja, new Vector3(0f, 0f, -0.27f), new Vector3(0.32f, 0.045f, 0.4f));
                    c.AgarreI = new Vector3(0.18f, 0f, -0.02f); c.AgarreD = new Vector3(-0.18f, 0f, -0.02f);   // se usa girado 180
                    // puerta de calle detras
                    c.Caja(Hueso.Puesto, Madera, new Vector3(0f, H * 0.55f, -0.55f), new Vector3(0.72f, H * 1.1f, 0.06f));
                    c.Esfera(Hueso.Puesto, Paja, new Vector3(0.26f, H * 0.52f, -0.5f), 0.035f, null, 8);
                    for (int i = 0; i < 5; i++) c.Esfera(Hueso.Puesto, Paja * 0.75f, new Vector3(-0.3f + i * 0.15f, H * (0.3f + 0.04f * (i % 3)), 0.85f - 0.04f * (i % 2)), 0.02f, null, 6);
                    break;
                case "bolsa_basura":
                    // origen = nudo
                    c.Cono(Hueso.Objeto, Negro, new Vector3(0f, -0.06f, 0f), 0.08f, 0.02f, 0.12f);
                    c.Esfera(Hueso.Objeto, Negro, new Vector3(0f, -0.24f, 0f), 0.16f, new Vector3(1f, 0.95f, 1f));
                    c.Caja(Hueso.Objeto, c.Detalle, new Vector3(0f, -0.01f, 0f), new Vector3(0.06f, 0.025f, 0.025f));
                    // canasto de basura de la vereda, sobre un poste
                    c.Cilindro(Hueso.Puesto, Metal, new Vector3(0f, H * 0.27f, 0.68f), 0.03f, H * 0.54f);
                    c.Caja(Hueso.Puesto, Metal, new Vector3(0f, H * 0.54f, 0.68f), new Vector3(0.5f, 0.02f, 0.34f));
                    for (int i = -2; i <= 2; i++)
                        for (int j = -1; j <= 1; j += 2) c.Barra(Hueso.Puesto, Metal, new Vector3(i * 0.12f, H * 0.54f, 0.68f + j * 0.16f), new Vector3(i * 0.12f, H * 0.54f + 0.16f, 0.68f + j * 0.16f), 0.01f);
                    break;
            }
        }

        public override void Rutina(CuerpoCivil c, Pose p, float t)
        {
            float H = c.H;
            p.puesto = true;
            switch (c.Ficha.Rutina)
            {
                case "barrer_vereda":
                    {
                        float s = Pose.Onda(t, 2f), golpe = Pose.Onda(t, 1f);
                        float roll = 26f * s, pitch = -34f - 9f * golpe;
                        float y = LargoEscoba * Mathf.Cos(pitch * Mathf.Deg2Rad) * Mathf.Cos(roll * Mathf.Deg2Rad) + 0.015f;
                        p.bajar = 0.08f; p.inclinar = 22f + 4f * golpe; p.girar = 18f * s; p.cabezaX = 18f; p.cabezaY = -6f * s;
                        p.pieI = new Vector3(-0.03f, 0f, 0.05f); p.pieD = new Vector3(0.03f, 0f, -0.04f);
                        p.Objeto(new Vector3(0.05f * s, y / H, 0.17f + 0.03f * golpe), new Vector3(pitch, 0f, roll));
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-1f, -0.5f, -0.3f); p.poloD = new Vector3(1f, -0.5f, -0.3f);
                        break;
                    }
                case "colgar_ropa":
                    {
                        // se agacha al canasto, se estira hasta la soga y pone los broches
                        float u = Pose.Ciclo(t, 4f) * 4f;
                        float abajo = 1f - Pose.Rampa(u, 0.3f, 1.5f) + Pose.Rampa(u, 3.0f, 4f);
                        float arriba = 1f - abajo;
                        float broche = arriba * Pose.Onda(t, 0.8f);
                        p.bajar = 0.3f * abajo; p.inclinar = 46f * abajo - 5f * arriba; p.girar = 24f * abajo; p.cabezaX = 20f * abajo - 16f * arriba;
                        p.cabezaY = 14f * arriba * Pose.Onda(t, 4f);
                        var bajoI = new Vector3(0.04f, 0.25f, 0.24f); var bajoD = new Vector3(0.18f, 0.25f, 0.2f);
                        var altoI = new Vector3(-0.11f, 0.96f + 0.02f * broche, 0.2f); var altoD = new Vector3(0.11f, 0.96f - 0.02f * broche, 0.2f);
                        var mi = Vector3.Lerp(bajoI, altoI, arriba) + Vector3.forward * 0.08f * Mathf.Sin(arriba * Mathf.PI);
                        var md = Vector3.Lerp(bajoD, altoD, arriba) + Vector3.forward * 0.08f * Mathf.Sin(arriba * Mathf.PI);
                        p.ManoI(mi.x, mi.y, mi.z); p.ManoD(md.x, md.y, md.z);
                        p.poloI = new Vector3(-1f, -0.3f, -0.4f); p.poloD = new Vector3(1f, -0.3f, -0.4f);
                        p.Objeto(new Vector3(0.19f, 0.1f / H, 0.18f), Vector3.zero);
                        break;
                    }
                case "regar_malvones":
                    {
                        float s = Pose.Onda(t, 4f), echa = Pose.Vaiven(t, 2f);
                        p.inclinar = 8f + 12f * echa; p.girar = 26f * s; p.cabezaX = 16f + 8f * echa; p.caderaX = 0.035f * s;
                        p.cabezaY = 7f * Pose.Onda(t, 1f);
                        var dir = Quaternion.Euler(0f, 30f * s, 0f);
                        var pos = dir * new Vector3(0.04f, 0f, 0.23f) + new Vector3(0f, 0.52f - 0.03f * echa, 0f);
                        p.Objeto(pos, new Vector3(6f + 30f * echa, 30f * s, 0f));
                        p.agarraD = true; p.poloD = new Vector3(1f, -0.4f, -0.5f);
                        p.ManoI(-0.07f, 0.52f, -0.1f); p.poloI = new Vector3(-1f, 0f, -0.3f);
                        break;
                    }
                case "pasear_perro":
                    {
                        // el perro tira de un lado a otro y el pibe lo sigue a los saltitos
                        float s = Pose.Onda(t, 4f), tiron = Pose.Vaiven(t, 1f);
                        float yaw = 180f - 55f * s;   // el perro queda adelante
                        var dir = Quaternion.Euler(0f, 55f * -s, 0f);
                        var mano = dir * new Vector3(0f, 0f, 0.15f + 0.09f * tiron) + new Vector3(0.05f, c.LPierna / H - 0.02f, 0f);
                        p.Objeto(mano, new Vector3(0f, yaw, 0f));
                        p.agarraD = true; p.poloD = new Vector3(1f, -0.3f, -0.6f);
                        p.girar = -30f * s; p.caderaGiro = -16f * s; p.cabezaY = -18f * s; p.cabezaX = 14f;
                        p.inclinar = 2f - 10f * tiron; p.caderaZ = 0.03f * tiron;
                        p.pieI = new Vector3(0f, 0.05f * Mathf.Max(0f, Pose.Onda(t, 1f)), 0.07f);
                        p.pieD = new Vector3(0f, 0.05f * Mathf.Max(0f, -Pose.Onda(t, 1f)), -0.07f);
                        p.adelanteI = 25f * Pose.Onda(t, 2f); p.abrirI = 28f; p.codoI = 35f;
                        break;
                    }
                case "cebar_mate":
                    {
                        // toma, baja, ceba con el termo y saluda con la cabeza al que pasa
                        float u = Pose.Ciclo(t, 4f) * 4f;
                        float toma = Pose.Rampa(u, 0.2f, 0.9f) - Pose.Rampa(u, 1.6f, 2.2f);
                        float ceba = Pose.Rampa(u, 2.1f, 2.7f) - Pose.Rampa(u, 3.4f, 3.95f);
                        p.Sentado(0.42f, 0.17f);
                        p.pieI.x = -0.04f; p.pieD.x = 0.04f;
                        p.inclinar = 2f - 9f * toma + 13f * ceba; p.cabezaX = 4f - 10f * toma + 18f * ceba; p.cabezaY = -26f * Pose.Onda(t, 4f) * (1f - toma);
                        float boca = (c.AltoHombro + c.LCuello + c.HCabeza * 0.25f - 0.42f * (c.LPierna - c.AltoPie)) / H;
                        var rodilla = new Vector3(0.09f, 0.39f, 0.2f);
                        var m = Vector3.Lerp(rodilla, new Vector3(0.02f, boca - 0.05f, 0.14f), toma);
                        m = Vector3.Lerp(m, new Vector3(0.015f, 0.38f, 0.22f), ceba);
                        p.Objeto(m, new Vector3(-28f * toma, 0f, 0f));
                        p.agarraD = true; p.poloD = new Vector3(1f, -0.6f, -0.2f);
                        var i = Vector3.Lerp(new Vector3(-0.16f, 0.36f, 0.14f), new Vector3(-0.05f, 0.45f, 0.21f), ceba);
                        p.ManoI(i.x, i.y, i.z); p.poloI = new Vector3(-1f, -0.3f, -0.3f);
                        break;
                    }
                case "hacer_jueguito":
                    {
                        const float T = 4f / 3f;
                        float u = Pose.Ciclo(t, T);
                        float vuelo = Mathf.Sin(u * Mathf.PI);   // la pelota sale del empeine y vuelve a caer
                        float patada = Pose.Vaiven(t, T, 0.5f); patada *= patada;
                        p.pieD = new Vector3(-0.02f, 0.16f * patada, 0.05f + 0.13f * patada);
                        p.pieI = new Vector3(-0.02f, 0f, -0.02f);
                        p.caderaX = -0.045f; p.bajar = 0.07f; p.ladear = -8f - 5f * patada; p.inclinar = 8f - 10f * patada;
                        p.cabezaX = 24f - 40f * vuelo * vuelo;
                        float pie = 0.042f + 0.16f * patada + 0.11f / H + 0.01f;
                        float alto = Mathf.Lerp(pie, 0.86f, 4f * u * (1f - u));
                        p.Objeto(new Vector3(0.04f, alto, 0.22f), new Vector3(360f * u, 0f, 0f));
                        p.adelanteI = 20f + 25f * patada; p.abrirI = 45f + 20f * patada; p.codoI = 30f;
                        p.adelanteD = -5f - 20f * patada; p.abrirD = 55f - 10f * patada; p.codoD = 45f;
                        break;
                    }
                case "sacudir_felpudo":
                    {
                        float s = Pose.Onda(t, 1f), lado = Pose.Onda(t, 4f);
                        p.inclinar = -2f + 8f * s; p.bajar = 0.04f - 0.03f * s; p.cabezaX = -8f - 6f * s;
                        p.girar = 22f * lado; p.cabezaY = -30f * lado;   // aparta la cara del polvo
                        p.pieI = new Vector3(-0.05f, 0f, 0.04f); p.pieD = new Vector3(0.05f, 0f, -0.04f);
                        var dir = Quaternion.Euler(0f, 22f * lado, 0f);
                        var pos = dir * new Vector3(0f, 0f, 0.2f) + new Vector3(0f, 0.63f + 0.1f * s, 0f);
                        p.Objeto(pos, new Vector3(-45f + 38f * Pose.Onda(t, 1f, -0.12f), 180f + 22f * lado, 0f));
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-1f, -0.7f, -0.2f); p.poloD = new Vector3(1f, -0.7f, -0.2f);
                        break;
                    }
                case "sacar_basura":
                    {
                        // toma impulso hacia atras y la revolea al canasto
                        float u = Pose.Ciclo(t, 4f) * 4f;
                        float atras = Pose.Rampa(u, 0.2f, 1.2f) - Pose.Rampa(u, 1.3f, 2.0f);
                        float sube = Pose.Rampa(u, 1.4f, 2.3f) - Pose.Rampa(u, 2.9f, 3.9f);
                        var pos = new Vector3(0.17f, 0.4f, 0.06f);
                        pos = Vector3.Lerp(pos, new Vector3(0.24f, 0.55f, -0.24f), atras);
                        pos = Vector3.Lerp(pos, new Vector3(0.07f, 0.82f, 0.29f), sube);
                        p.Objeto(pos, new Vector3(30f * atras - 45f * sube, 0f, 12f * (1f - sube)));
                        p.agarraD = true; p.poloD = new Vector3(1f, -0.6f, -0.4f);
                        p.inclinar = 6f + 14f * atras + 8f * sube; p.girar = 30f * atras - 10f * sube; p.bajar = 0.14f * atras;
                        p.cabezaY = -12f * atras; p.cabezaX = -12f * sube;
                        p.pieI = new Vector3(-0.02f, 0f, 0.1f); p.pieD = new Vector3(0.02f, 0f, -0.08f); p.caderaZ = -0.03f * atras + 0.05f * sube;
                        p.adelanteI = -25f * atras + 75f * sube; p.abrirI = 20f + 20f * atras; p.codoI = 20f;
                        break;
                    }
            }
        }
    }
}
