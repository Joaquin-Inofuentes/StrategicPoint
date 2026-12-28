using UnityEngine;

namespace SP.Vida.Gente
{
    // Oficios de calle.
    [FamiliaVida("calle", "civiles")]
    public sealed class Familia_Calle : FamiliaCivil
    {
        static readonly Color Metal = new Color(0.62f, 0.65f, 0.7f), Negro = new Color(0.08f, 0.08f, 0.09f), Blanco = new Color(0.93f, 0.93f, 0.9f),
            Rojo = new Color(0.8f, 0.12f, 0.08f), Madera = new Color(0.55f, 0.36f, 0.19f), Paja = new Color(0.82f, 0.67f, 0.3f),
            Cuero = new Color(0.42f, 0.24f, 0.11f), Oro = new Color(0.95f, 0.75f, 0.2f);

        const float LargoEscoba = 0.5f;
        static readonly Vector3 Mastil = new Vector3(-0.87f, 0.49f, 0f);

        public override void Vestir(CuerpoCivil c)
        {
            float H = c.H, r = c.HCabeza * 0.5f;
            switch (c.Ficha.Objeto)
            {
                case "escobillon":
                    // origen = donde lo agarra al llevarlo, con el cabo en el piso y el cepillo arriba (+Y)
                    c.Barra(Hueso.Objeto, Madera, new Vector3(0f, -0.89f, 0f), new Vector3(0f, LargoEscoba, 0f), 0.017f);
                    c.Caja(Hueso.Objeto, Madera * 0.8f, new Vector3(0f, LargoEscoba, 0f), new Vector3(0.38f, 0.06f, 0.07f), default, 0.012f);
                    c.Caja(Hueso.Objeto, Paja, new Vector3(0f, LargoEscoba + 0.08f, 0f), new Vector3(0.4f, 0.11f, 0.09f), default, 0.015f);
                    c.AgarreD = Vector3.zero;
                    // tacho rodante a un costado y papeles en el cordon
                    c.Cono(Hueso.Puesto, new Color(0.95f, 0.5f, 0.08f), new Vector3(-0.62f, 0.42f, -0.05f), 0.17f, 0.23f, 0.62f);
                    c.Cilindro(Hueso.Puesto, Negro, new Vector3(-0.62f, 0.75f, -0.05f), 0.245f, 0.04f, default, 12);
                    for (int i = -1; i <= 1; i += 2) c.Cilindro(Hueso.Puesto, Negro, new Vector3(-0.62f + i * 0.2f, 0.09f, -0.14f), 0.09f, 0.05f, new Vector3(0f, 0f, 90f), 10);
                    c.Caja(Hueso.Puesto, Metal, new Vector3(0f, 0.02f, 0.98f), new Vector3(1.2f, 0.04f, 0.1f));
                    c.Caja(Hueso.Puesto, Blanco, new Vector3(-0.16f, 0.02f, 0.72f), new Vector3(0.11f, 0.03f, 0.08f), new Vector3(0f, 30f, 0f));
                    c.Caja(Hueso.Puesto, Rojo, new Vector3(0.13f, 0.025f, 0.83f), new Vector3(0.07f, 0.05f, 0.07f), new Vector3(0f, 55f, 0f), 0.015f);
                    c.Caja(Hueso.Puesto, Paja, new Vector3(0.3f, 0.015f, 0.68f), new Vector3(0.09f, 0.02f, 0.06f), new Vector3(0f, -20f, 0f));
                    break;
                case "cartera_cartas":
                    c.Caja(Hueso.Objeto, Cuero, new Vector3(0f, -0.08f, 0f), new Vector3(0.14f, 0.26f, 0.32f), default, 0.035f);
                    c.Caja(Hueso.Objeto, Cuero * 0.75f, new Vector3(0.01f, 0.01f, 0f), new Vector3(0.155f, 0.1f, 0.33f), default, 0.02f);
                    for (int i = 0; i < 3; i++) c.Caja(Hueso.Objeto, Blanco, new Vector3(-0.02f + i * 0.02f, 0.09f, -0.09f + i * 0.08f), new Vector3(0.012f, 0.1f, 0.11f), new Vector3(-12f + i * 14f, 0f, 0f));
                    c.Barra(Hueso.Columna2, Cuero, new Vector3(-c.AnchoTorso * 0.42f, c.LTorso * 0.52f, c.ProfTorso * 0.3f), new Vector3(c.AnchoTorso * 0.54f, -c.LTorso * 0.42f, c.ProfTorso * 0.56f), 0.015f);
                    // mazo en la izquierda, carta en la derecha
                    c.Caja(Hueso.ManoI, Blanco, new Vector3(0f, -c.LMano * 0.8f, 0.04f), new Vector3(0.05f, 0.11f, 0.16f));
                    c.Caja(Hueso.ManoD, Blanco, new Vector3(0f, -c.LMano * 0.9f, 0.06f), new Vector3(0.012f, 0.1f, 0.15f));
                    // buzon de pie
                    c.Cilindro(Hueso.Puesto, Negro, new Vector3(0.08f, H * 0.19f, 0.6f), 0.04f, H * 0.38f);
                    c.Caja(Hueso.Puesto, Rojo, new Vector3(0.08f, H * 0.47f, 0.6f), new Vector3(0.28f, H * 0.2f, 0.24f), default, 0.05f);
                    c.Caja(Hueso.Puesto, Negro, new Vector3(0.08f, H * 0.572f, 0.54f), new Vector3(0.18f, 0.012f, 0.035f));
                    break;
                case "guitarra":
                    {
                        // origen = boca de la caja; el mastil sale hacia la izquierda y arriba
                        var tapa = new Color(0.86f, 0.55f, 0.2f);
                        var plano = new Vector3(90f, 0f, 0f);
                        c.Cilindro(Hueso.Objeto, tapa, new Vector3(0.09f, -0.05f, 0f), 0.175f, 0.09f, plano, 14);
                        c.Cilindro(Hueso.Objeto, tapa, new Vector3(-0.08f, 0.045f, 0f), 0.13f, 0.092f, plano, 14);
                        c.Cilindro(Hueso.Objeto, Negro, new Vector3(0f, 0f, 0.048f), 0.05f, 0.008f, plano, 10);
                        c.Caja(Hueso.Objeto, Negro, new Vector3(0.12f, -0.068f, 0.05f), new Vector3(0.025f, 0.09f, 0.012f), new Vector3(0f, 0f, -30f));
                        c.Barra(Hueso.Objeto, Cuero, Mastil * 0.12f + Vector3.forward * 0.035f, Mastil * 0.6f + Vector3.forward * 0.035f, 0.025f);
                        c.Caja(Hueso.Objeto, Negro, Mastil * 0.66f + Vector3.forward * 0.035f, new Vector3(0.12f, 0.07f, 0.03f), new Vector3(0f, 0f, -29f), 0.008f);
                        c.AgarreI = Mastil * 0.42f + Vector3.forward * 0.035f; c.AgarreD = new Vector3(0.03f, -0.01f, 0.08f);
                        // estuche abierto con monedas
                        c.Caja(Hueso.Puesto, Negro, new Vector3(0.05f, 0.04f, 0.62f), new Vector3(0.86f, 0.07f, 0.3f), new Vector3(0f, 8f, 0f), 0.02f);
                        c.Caja(Hueso.Puesto, Rojo * 0.7f, new Vector3(0.05f, 0.08f, 0.62f), new Vector3(0.78f, 0.015f, 0.23f), new Vector3(0f, 8f, 0f));
                        for (int i = 0; i < 3; i++) c.Cilindro(Hueso.Puesto, Oro, new Vector3(-0.15f + i * 0.17f, 0.095f, 0.6f + (i % 2) * 0.05f), 0.03f, 0.01f);
                        break;
                    }
                case "microfono":
                    c.Cilindro(Hueso.Objeto, Negro, new Vector3(0f, 0.02f, 0f), 0.019f, 0.17f);
                    c.Caja(Hueso.Objeto, Rojo, new Vector3(0f, 0.095f, 0f), new Vector3(0.065f, 0.06f, 0.065f), default, 0.008f);
                    c.Esfera(Hueso.Objeto, Negro, new Vector3(0f, 0.155f, 0f), 0.042f);
                    // anotador en la izquierda
                    c.Caja(Hueso.ManoI, Paja, new Vector3(0f, -c.LMano * 0.8f, 0.05f), new Vector3(0.03f, 0.17f, 0.12f));
                    c.Caja(Hueso.ManoI, Blanco, new Vector3(0.018f, -c.LMano * 0.8f, 0.05f), new Vector3(0.008f, 0.15f, 0.1f));
                    // camara de television en tripode, a su izquierda
                    for (int i = 0; i < 3; i++)
                    {
                        var pie = new Vector3(-0.85f, 0f, 0.35f) + Quaternion.Euler(0f, i * 120f, 0f) * new Vector3(0f, 0f, 0.24f);
                        c.Barra(Hueso.Puesto, Metal, pie, new Vector3(-0.85f, H * 0.66f, 0.35f), 0.018f);
                    }
                    c.Caja(Hueso.Puesto, Negro, new Vector3(-0.85f, H * 0.71f, 0.35f), new Vector3(0.34f, 0.18f, 0.18f), new Vector3(0f, -12f, 0f), 0.02f);
                    c.Cilindro(Hueso.Puesto, Metal, new Vector3(-0.66f, H * 0.71f, 0.39f), 0.06f, 0.1f, new Vector3(0f, -12f, 90f), 10);
                    break;
                case "cajon_lustrar":
                    // origen = centro del cajon
                    c.Caja(Hueso.Objeto, Madera, Vector3.zero, new Vector3(0.18f, 0.17f, 0.3f), default, 0.012f);
                    c.Caja(Hueso.Objeto, Oro, new Vector3(0.093f, 0f, 0f), new Vector3(0.006f, 0.07f, 0.18f));
                    c.Caja(Hueso.Objeto, Cuero, new Vector3(0f, 0.105f, 0f), new Vector3(0.09f, 0.04f, 0.14f), default, 0.01f);
                    c.Cilindro(Hueso.Objeto, Negro, new Vector3(0.04f, 0.11f, 0.11f), 0.03f, 0.045f);
                    for (int i = 0; i < 2; i++)
                    {
                        var mano = i == 0 ? Hueso.ManoI : Hueso.ManoD;
                        c.Caja(mano, Madera, new Vector3(0f, -c.LMano * 0.8f, 0.01f), new Vector3(0.05f, 0.035f, 0.13f), default, 0.01f);
                        c.Caja(mano, Negro, new Vector3(0f, -c.LMano * 1.05f, 0.01f), new Vector3(0.045f, 0.035f, 0.12f));
                    }
                    // cliente: zapato apoyado sobre el cajon, pierna y silla
                    c.Caja(Hueso.Puesto, Negro, new Vector3(0f, 0.34f, 0.38f), new Vector3(0.11f, 0.08f, 0.24f), default, 0.035f);
                    c.Barra(Hueso.Puesto, new Color(0.45f, 0.45f, 0.52f), new Vector3(0f, 0.37f, 0.47f), new Vector3(0f, 0.6f, 0.68f), 0.06f, 8);
                    c.Barra(Hueso.Puesto, new Color(0.45f, 0.45f, 0.52f), new Vector3(0f, 0.6f, 0.68f), new Vector3(0f, 0.56f, 0.96f), 0.075f, 8);
                    c.Caja(Hueso.Puesto, Madera, new Vector3(0f, 0.47f, 0.98f), new Vector3(0.42f, 0.05f, 0.36f));
                    c.Caja(Hueso.Puesto, Madera, new Vector3(0f, 0.88f, 1.15f), new Vector3(0.42f, 0.09f, 0.04f));
                    for (int i = -1; i <= 1; i += 2) c.Barra(Hueso.Puesto, Madera, new Vector3(i * 0.18f, 0.46f, 1.13f), new Vector3(i * 0.18f, 0.9f, 1.15f), 0.022f);
                    for (int i = -1; i <= 1; i += 2) for (int j = -1; j <= 1; j += 2) c.Barra(Hueso.Puesto, Madera, new Vector3(i * 0.18f, 0f, 0.98f + j * 0.15f), new Vector3(i * 0.18f, 0.46f, 0.98f + j * 0.15f), 0.022f);
                    break;
                case "antorcha":
                    c.Cilindro(Hueso.Objeto, c.Detalle, new Vector3(0f, 0.16f, 0f), 0.028f, 0.62f);
                    c.Cono(Hueso.Objeto, c.Detalle, new Vector3(0f, 0.51f, 0f), 0.04f, 0.12f, 0.09f);
                    c.Cono(Hueso.Objeto, new Color(1f, 0.5f, 0.06f), new Vector3(0f, 0.67f, 0f), 0.1f, 0.004f, 0.25f);
                    // corona de puntas y tablilla
                    for (int i = -3; i <= 3; i++)
                    {
                        var dir = Quaternion.Euler(0f, 0f, i * 25f) * Vector3.up;
                        c.Cono(Hueso.Cabeza, c.Detalle, new Vector3(0f, r * 1.45f, r * 0.15f) + dir * r * 1.3f, r * 0.2f, 0.002f, r * 1.3f, new Vector3(0f, 0f, i * 25f), 6);
                    }
                    c.Aro(Hueso.Cabeza, c.Detalle, new Vector3(0f, r * 1.55f, 0f), r * 0.95f, r * 0.2f);
                    c.Caja(Hueso.ManoI, c.Detalle * 0.85f, new Vector3(0.02f, -c.LMano * 0.8f, 0.07f), new Vector3(0.035f, 0.3f, 0.2f), default, 0.008f);
                    // lata con monedas
                    c.Cilindro(Hueso.Puesto, Metal, new Vector3(0f, 0.08f, 0.62f), 0.13f, 0.16f, default, 12);
                    for (int i = 0; i < 4; i++) c.Cilindro(Hueso.Puesto, Oro, new Vector3(-0.06f + i * 0.04f, 0.165f, 0.6f + (i % 2) * 0.04f), 0.035f, 0.012f);
                    break;
                case "pelotas":
                    {
                        // tres pelotas en ronda alrededor del origen
                        for (int i = 0; i < 3; i++)
                        {
                            var p = Quaternion.Euler(0f, 0f, i * 120f) * new Vector3(0f, 0.22f, 0f);
                            c.Esfera(Hueso.Objeto, i == 0 ? Rojo : i == 1 ? Oro : new Color(0.1f, 0.45f, 0.9f), p, 0.065f);
                        }
                        c.AgarreI = new Vector3(-0.17f, -0.12f, 0f); c.AgarreD = new Vector3(0.17f, -0.12f, 0f);
                        // gorro de dos puntas
                        for (int i = -1; i <= 1; i += 2)
                        {
                            var dir = Quaternion.Euler(0f, 0f, -i * 55f) * Vector3.up;
                            c.Cono(Hueso.Cabeza, i < 0 ? Rojo : c.Detalle, new Vector3(0f, r * 1.75f, 0f) + dir * r * 0.95f, r * 0.55f, r * 0.08f, r * 1.7f, new Vector3(0f, 0f, -i * 55f));
                            c.Esfera(Hueso.Cabeza, Oro, new Vector3(0f, r * 1.75f, 0f) + dir * r * 1.85f, r * 0.24f, null, 8);
                        }
                        // gorra en el piso para las monedas
                        c.Cono(Hueso.Puesto, c.Detalle, new Vector3(-0.32f, 0.05f, 0.5f), 0.13f, 0.09f, 0.1f);
                        break;
                    }
                case "camara":
                    c.Caja(Hueso.Objeto, Negro, Vector3.zero, new Vector3(0.2f, 0.13f, 0.09f), default, 0.015f);
                    c.Caja(Hueso.Objeto, Metal, new Vector3(0f, 0.075f, 0f), new Vector3(0.2f, 0.025f, 0.09f));
                    c.Cilindro(Hueso.Objeto, Negro, new Vector3(0.015f, 0f, 0.11f), 0.055f, 0.14f, new Vector3(90f, 0f, 0f), 12);
                    c.Cilindro(Hueso.Objeto, Metal, new Vector3(0.015f, 0f, 0.185f), 0.063f, 0.022f, new Vector3(90f, 0f, 0f), 12);
                    c.Caja(Hueso.Objeto, Blanco, new Vector3(-0.055f, 0.12f, 0f), new Vector3(0.075f, 0.065f, 0.06f), default, 0.01f);
                    c.AgarreI = new Vector3(-0.1f, -0.02f, 0f); c.AgarreD = new Vector3(0.1f, -0.02f, 0f);
                    // fotos colgadas en un cordel
                    for (int i = -1; i <= 1; i += 2) c.Barra(Hueso.Puesto, Madera, new Vector3(i * 0.7f, 0f, -0.55f), new Vector3(i * 0.7f, 1.15f, -0.55f), 0.025f);
                    c.Barra(Hueso.Puesto, Negro, new Vector3(-0.7f, 1.12f, -0.55f), new Vector3(0.7f, 1.12f, -0.55f), 0.008f);
                    for (int i = 0; i < 4; i++)
                    {
                        c.Caja(Hueso.Puesto, Blanco, new Vector3(-0.48f + i * 0.32f, 0.98f, -0.55f), new Vector3(0.2f, 0.25f, 0.012f));
                        c.Caja(Hueso.Puesto, i % 2 == 0 ? new Color(0.35f, 0.55f, 0.75f) : new Color(0.6f, 0.45f, 0.3f), new Vector3(-0.48f + i * 0.32f, 1.0f, -0.541f), new Vector3(0.16f, 0.17f, 0.006f));
                    }
                    break;
            }
        }

        public override void Rutina(CuerpoCivil c, Pose p, float t)
        {
            float H = c.H;
            p.puesto = true;
            switch (c.Ficha.Rutina)
            {
                case "barrer_cordon":
                    {
                        // empuja la basura hacia adelante y vuelve con el cepillo apenas levantado
                        float u = Pose.Ciclo(t, 2f);
                        bool empuja = u < 0.6f;
                        float k = empuja ? Pose.Rampa(u, 0f, 0.6f) : 1f - Pose.Rampa(u, 0.6f, 1f);
                        float alza = empuja ? 0f : 0.1f * Mathf.Sin((u - 0.6f) / 0.4f * Mathf.PI);
                        var punta = new Vector3(0.08f - 0.16f * k, 0.07f + alza, Mathf.Lerp(0.55f, 0.92f, k));
                        var mango = new Vector3(0.13f * H, (0.61f - 0.04f * k) * H, 0.12f + 0.12f * k);   // mano de arriba
                        var dir = (punta - mango).normalized;
                        var pos = mango + dir * 0.55f;
                        punta = pos + dir * LargoEscoba;
                        var abajo = mango + dir * 0.36f;
                        p.inclinar = 6f + 20f * k; p.girar = -14f * Pose.Onda(t, 4f); p.cabezaX = 16f; p.bajar = 0.05f + 0.06f * k;
                        p.pieI = new Vector3(0f, 0f, 0.09f); p.pieD = new Vector3(0f, 0f, -0.06f);
                        p.Objeto(pos / H, Quaternion.FromToRotation(Vector3.up, dir).eulerAngles);
                        p.ManoD(mango.x / H, mango.y / H, mango.z / H); p.ManoI(abajo.x / H, abajo.y / H, abajo.z / H);
                        p.poloI = new Vector3(-1f, -0.3f, -0.4f); p.poloD = new Vector3(0.4f, -1f, -0.3f);
                        break;
                    }
                case "repartir_cartas":
                    {
                        // saca una carta del mazo, la mete en la ranura del buzon y vuelve
                        float u = Pose.Ciclo(t, 2f);
                        float k = Pose.Rampa(u, 0.15f, 0.5f) - Pose.Rampa(u, 0.65f, 0.95f);
                        var mazo = new Vector3(-0.02f, 0.62f, 0.14f);
                        var ranura = new Vector3(0.05f, 0.64f, 0.5f / H);
                        var m = Vector3.Lerp(mazo, ranura, k) + Vector3.up * 0.07f * Mathf.Sin(k * Mathf.PI);
                        p.ManoD(m.x, m.y, m.z);
                        p.ManoI(-0.09f, 0.61f, 0.14f);
                        p.inclinar = 3f + 17f * k; p.girar = -6f * k; p.caderaZ = 0.03f * k;
                        p.cabezaX = 20f - 16f * k; p.cabezaY = -30f * Mathf.Max(0f, Pose.Onda(t, 4f)) * (1f - k);
                        p.pieD = new Vector3(0f, 0f, -0.07f);
                        break;
                    }
                case "rasguear_guitarra":
                    {
                        float ritmo = Pose.Onda(t, 0.8f), largo = Pose.Onda(t, 4f);
                        float cad = c.LPierna / H;
                        var giro = Quaternion.Euler(0f, 8f * largo, -5f * Pose.Onda(t, 2f));
                        var pos = new Vector3(0.02f * H, (cad + 0.1f) * H, c.ProfTorso * 0.5f + 0.17f);
                        p.girar = 9f * largo; p.ladear = 7f * Pose.Onda(t, 2f); p.cabezaX = 6f + 8f * Pose.Onda(t, 1.333f); p.cabezaY = -16f * largo;
                        p.pieD = new Vector3(0f, 0.03f * Mathf.Max(0f, Pose.Onda(t, 1f)), 0.07f);
                        p.Objeto(pos / H, giro.eulerAngles);
                        var trastes = pos + giro * (Mastil * (0.4f + 0.08f * Pose.Onda(t, 2f)) + Vector3.forward * 0.05f);
                        var cuerdas = pos + giro * new Vector3(0.04f, -0.01f + 0.085f * ritmo, 0.09f);
                        p.ManoI(trastes.x / H, trastes.y / H, trastes.z / H);
                        p.ManoD(cuerdas.x / H, cuerdas.y / H, cuerdas.z / H);
                        p.poloI = new Vector3(-0.6f, -1f, -0.2f); p.poloD = new Vector3(1f, 0.2f, -0.4f);
                        break;
                    }
                case "entrevistar":
                    {
                        // pregunta a su boca, estira el microfono al entrevistado, asiente
                        float u = Pose.Ciclo(t, 4f);
                        float k = Pose.Rampa(u, 0.28f, 0.45f) - Pose.Rampa(u, 0.8f, 0.97f);
                        float boca = (c.AltoHombro + c.LCuello + c.HCabeza * 0.12f) / H;
                        var m = Vector3.Lerp(new Vector3(0.035f, boca, 0.11f), new Vector3(0.2f, 0.69f, 0.31f), k);
                        p.ManoD(m.x, m.y, m.z); p.poloD = new Vector3(1f, -1f, 0f);
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero; p.objetoGiro = new Vector3(Mathf.Lerp(-22f, 25f, k), 0f, Mathf.Lerp(0f, -35f, k));
                        p.ManoI(-0.11f, 0.63f + 0.012f * Pose.Onda(t, 0.5f) * k, 0.17f);
                        p.girar = 22f * k; p.inclinar = 2f + 9f * k; p.cabezaY = 10f * k; p.cabezaX = 10f * Pose.Vaiven(t, 0.8f) * k;
                        p.pieD = new Vector3(0f, 0f, 0.09f * k);
                        break;
                    }
                case "lustrar_zapato":
                    {
                        float s = Pose.Onda(t, 0.8f);
                        p.Arrodillado();
                        p.inclinar = 30f + 3f * Pose.Onda(t, 4f); p.cabezaX = 8f; p.cabezaY = 8f * Pose.Onda(t, 4f); p.girar = 7f * s;
                        p.Objeto(new Vector3(0f, 0.17f / H, 0.35f / H), Vector3.zero);
                        // cepillos a los dos lados del zapato, en contrafase
                        p.ManoI(-0.12f / H, (0.4f + 0.06f * s) / H, 0.32f / H);
                        p.ManoD(0.12f / H, (0.4f - 0.06f * s) / H, 0.32f / H);
                        p.poloI = new Vector3(-1f, 0f, -0.3f); p.poloD = new Vector3(1f, 0f, -0.3f);
                        break;
                    }
                case "posar_estatua":
                    {
                        // dos poses quietas: antorcha en alto / antorcha al frente con reverencia
                        float u = Pose.Ciclo(t, 4f);
                        float k = Pose.Rampa(u, 0.35f, 0.5f) - Pose.Rampa(u, 0.85f, 1f);
                        float alto = c.AltoHombro / H;
                        var der = Vector3.Lerp(new Vector3(0.23f, alto + 0.01f, 0.11f), new Vector3(0.21f, alto - 0.13f, 0.22f), k);
                        var izq = Vector3.Lerp(new Vector3(-0.09f, 0.63f, 0.14f), new Vector3(-0.27f, 0.7f, 0.13f), k);
                        p.ManoD(der.x, der.y, der.z); p.ManoI(izq.x, izq.y, izq.z);
                        p.poloD = new Vector3(1f, -0.2f, 0f); p.poloI = new Vector3(-1f, -0.6f, -0.3f);
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero; p.objetoGiro = new Vector3(18f * k, 0f, -30f * k);
                        p.girar = -26f * k; p.ladear = -6f * k; p.cabezaY = 34f * k; p.cabezaX = -10f + 22f * k;
                        p.pieI = new Vector3(-0.05f * k, 0f, 0.09f * k);
                        break;
                    }
                case "hacer_malabares":
                    {
                        float giro = t * 360f;   // una vuelta por segundo; las tres pelotas son simetricas
                        float a = t * Mathf.PI * 2f / 1.333f;
                        float vx = 0.035f * Pose.Onda(t, 4f);
                        float centro = c.AltoHombro / H + 0.03f;
                        p.Objeto(new Vector3(vx, centro, 0.25f), new Vector3(0f, 0f, giro % 360f));
                        p.ManoI(vx - 0.12f - 0.035f * Mathf.Cos(a), centro - 0.14f + 0.055f * Mathf.Sin(a), 0.23f);
                        p.ManoD(vx + 0.12f + 0.035f * Mathf.Cos(a), centro - 0.14f - 0.055f * Mathf.Sin(a), 0.23f);
                        p.poloI = new Vector3(-1f, -1f, 0f); p.poloD = new Vector3(1f, -1f, 0f);
                        p.cabezaX = -14f; p.cabezaY = 12f * Pose.Onda(t, 1.333f); p.ladear = 8f * Pose.Onda(t, 4f); p.caderaX = vx;
                        p.bajar = 0.03f + 0.06f * Pose.Vaiven(t, 0.8f);
                        p.pieI = new Vector3(-0.05f, 0f, 0f); p.pieD = new Vector3(0.05f, 0f, 0f);
                        break;
                    }
                case "cazar_foto":
                    {
                        // encuadra de pie hacia un lado, baja en cuclillas hacia el otro y dispara
                        float u = Pose.Ciclo(t, 4f);
                        float k = Pose.Rampa(u, 0.3f, 0.55f) - Pose.Rampa(u, 0.75f, 1f);
                        float yaw = Mathf.Lerp(28f, -32f, k);
                        float ojos = (c.AltoHombro + c.LCuello + c.HCabeza * 0.5f) / H - 0.36f * k * c.LPierna / H;
                        float clic = Mathf.Max(0f, Pose.Onda(t, 2f, -0.2f));
                        var frente = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
                        p.bajar = 0.38f * k; p.pieI = new Vector3(-0.04f, 0f, 0.1f * k); p.pieD = new Vector3(0.04f, 0f, -0.09f * k);
                        p.inclinar = 4f + 7f * k; p.cabezaX = -12f * k; p.girar = yaw * 0.7f; p.cabezaY = yaw * 0.3f; p.caderaGiro = yaw * 0.2f;
                        var pos = new Vector3(0f, ojos - 0.008f * clic, 0.05f * k) + frente * (c.HCabeza * 0.5f / H + 0.07f);
                        p.Objeto(pos, new Vector3(6f * clic, yaw, -12f * k));
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-1f, -0.8f, 0f); p.poloD = new Vector3(1f, -0.8f, 0f);
                        break;
                    }
            }
        }
    }
}
