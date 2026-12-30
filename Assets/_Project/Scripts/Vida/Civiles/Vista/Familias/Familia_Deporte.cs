using UnityEngine;

namespace SP.Vida.Gente
{
    // Deporte y ocio de adultos.
    [FamiliaVida("deporte", "civiles")]
    public sealed class Familia_Deporte : FamiliaCivil
    {
        static readonly Color Metal = new Color(0.62f, 0.65f, 0.7f), Negro = new Color(0.08f, 0.08f, 0.09f), Blanco = new Color(0.93f, 0.93f, 0.9f),
            Madera = new Color(0.5f, 0.33f, 0.18f), Cuero = new Color(0.45f, 0.16f, 0.08f), Verde = new Color(0.18f, 0.45f, 0.3f),
            Naranja = new Color(0.9f, 0.42f, 0.08f), Amarillo = new Color(0.85f, 0.95f, 0.2f), Cancha = new Color(0.72f, 0.55f, 0.32f);

        const float RadioBasquet = 0.125f, RadioRueda = 0.3f;

        public override void Vestir(CuerpoCivil c)
        {
            float H = c.H;
            switch (c.Ficha.Objeto)
            {
                case "guantes_box":
                    c.Esfera(Hueso.ManoI, c.Detalle, new Vector3(0f, -c.LMano * 0.65f, 0.01f), 0.08f, new Vector3(0.95f, 1.15f, 1.05f));
                    c.Esfera(Hueso.ManoD, c.Detalle, new Vector3(0f, -c.LMano * 0.65f, 0.01f), 0.08f, new Vector3(0.95f, 1.15f, 1.05f));
                    // bolsa colgada de un soporte
                    c.Capsula(Hueso.Puesto, Cuero, new Vector3(0f, H * 0.68f, 0.86f), 0.17f, 0.85f, default, 12);
                    c.Cilindro(Hueso.Puesto, Negro, new Vector3(0f, H * 0.82f, 0.86f), 0.175f, 0.06f, default, 12);
                    c.Barra(Hueso.Puesto, Metal, new Vector3(0f, H * 0.68f + 0.4f, 0.86f), new Vector3(0f, H * 1.14f, 0.86f), 0.012f);
                    c.Barra(Hueso.Puesto, Negro, new Vector3(0f, H * 1.14f, 0.86f), new Vector3(0f, H * 1.14f, 1.4f), 0.035f);
                    c.Barra(Hueso.Puesto, Negro, new Vector3(0f, 0f, 1.4f), new Vector3(0f, H * 1.14f, 1.4f), 0.045f);
                    c.Caja(Hueso.Puesto, Negro, new Vector3(0f, 0.03f, 1.4f), new Vector3(0.7f, 0.06f, 0.4f));
                    break;
                case "barra_pesas":
                    c.Cilindro(Hueso.Objeto, Metal, Vector3.zero, 0.02f, 1.3f, new Vector3(0f, 0f, 90f));
                    for (int i = -1; i <= 1; i += 2)
                    {
                        c.Cilindro(Hueso.Objeto, Negro, new Vector3(i * 0.52f, 0f, 0f), 0.2f, 0.06f, new Vector3(0f, 0f, 90f), 14);
                        c.Cilindro(Hueso.Objeto, c.Detalle, new Vector3(i * 0.59f, 0f, 0f), 0.15f, 0.06f, new Vector3(0f, 0f, 90f), 14);
                    }
                    c.AgarreI = new Vector3(-0.32f, 0f, 0f); c.AgarreD = new Vector3(0.32f, 0f, 0f);
                    c.Caja(Hueso.Puesto, Madera, new Vector3(0f, 0.008f, 0.1f), new Vector3(1.5f, 0.016f, 1.0f));
                    break;
                case "colchoneta":
                    c.Cilindro(Hueso.Objeto, c.Detalle, Vector3.zero, 0.085f, 0.62f, new Vector3(90f, 0f, 0f), 12);
                    c.Cilindro(Hueso.Objeto, Negro, new Vector3(0f, 0f, 0.18f), 0.09f, 0.035f, new Vector3(90f, 0f, 0f), 12);
                    c.Cilindro(Hueso.Objeto, Negro, new Vector3(0f, 0f, -0.18f), 0.09f, 0.035f, new Vector3(90f, 0f, 0f), 12);
                    c.Caja(Hueso.Puesto, c.Detalle, new Vector3(0f, 0.006f, 0.05f), new Vector3(0.75f, 0.012f, 1.7f));
                    break;
                case "raqueta":
                    // origen = puño, la raqueta sale hacia +Z
                    c.Cilindro(Hueso.Objeto, Negro, new Vector3(0f, 0f, 0.06f), 0.022f, 0.2f, new Vector3(90f, 0f, 0f));
                    c.Barra(Hueso.Objeto, c.Detalle, new Vector3(0f, 0f, 0.15f), new Vector3(0f, 0f, 0.3f), 0.018f);
                    c.Aro(Hueso.Objeto, c.Detalle, new Vector3(0f, 0f, 0.45f), 0.15f, 0.03f);
                    for (int i = -2; i <= 2; i++)
                    {
                        c.Caja(Hueso.Objeto, Blanco, new Vector3(i * 0.05f, 0f, 0.45f), new Vector3(0.005f, 0.005f, 0.28f - Mathf.Abs(i) * 0.03f));
                        c.Caja(Hueso.Objeto, Blanco, new Vector3(0f, 0f, 0.45f + i * 0.05f), new Vector3(0.28f - Mathf.Abs(i) * 0.03f, 0.005f, 0.005f));
                    }
                    c.Esfera(Hueso.ManoI, Amarillo, new Vector3(0f, -c.LMano * 0.9f, 0.02f), 0.05f, null, 8);
                    // red de la cancha
                    for (int i = -1; i <= 1; i += 2) c.Cilindro(Hueso.Puesto, Metal, new Vector3(i * 1.0f, 0.4f, 2.1f), 0.035f, 0.8f);
                    c.Caja(Hueso.Puesto, Blanco, new Vector3(0f, 0.76f, 2.1f), new Vector3(2.0f, 0.07f, 0.02f));
                    for (int i = 0; i < 4; i++) c.Caja(Hueso.Puesto, Negro, new Vector3(0f, 0.24f + i * 0.13f, 2.1f), new Vector3(2.0f, 0.012f, 0.008f));
                    for (int i = -5; i <= 5; i++) c.Caja(Hueso.Puesto, Negro, new Vector3(i * 0.18f, 0.48f, 2.1f), new Vector3(0.01f, 0.56f, 0.008f));
                    break;
                case "pelota_basquet":
                    c.Esfera(Hueso.Objeto, Naranja, Vector3.zero, RadioBasquet, null, 14);
                    c.Aro(Hueso.Objeto, Negro, Vector3.zero, RadioBasquet, 0.008f);
                    c.Aro(Hueso.Objeto, Negro, Vector3.zero, RadioBasquet, 0.008f, new Vector3(0f, 0f, 90f));
                    // aro de basquet de plaza, detras de él
                    c.Cilindro(Hueso.Puesto, Metal, new Vector3(-0.75f, 1.0f, -0.65f), 0.045f, 2.0f);
                    c.Caja(Hueso.Puesto, Blanco, new Vector3(-0.75f, 1.98f, -0.58f), new Vector3(0.66f, 0.44f, 0.04f));
                    c.Aro(Hueso.Puesto, Naranja, new Vector3(-0.75f, 1.86f, -0.38f), 0.18f, 0.03f);
                    break;
                case "bicicleta":
                    {
                        // origen = asiento; adelante +Z
                        float piso = -(c.LPierna - 0.02f * H), eje = piso + RadioRueda;
                        var trasero = new Vector3(0f, eje, -0.12f); var delantero = new Vector3(0f, eje, 0.76f);
                        var motor = new Vector3(0f, piso + 0.28f, 0.22f); var bajoSilla = new Vector3(0f, -0.06f, 0.03f);
                        var cabezal = new Vector3(0f, -0.04f, 0.57f); var manubrio = new Vector3(0f, 0.12f, 0.52f);
                        foreach (var r in new[] { trasero, delantero })
                        {
                            c.Aro(Hueso.Objeto, Negro, r, RadioRueda - 0.02f, 0.04f, new Vector3(0f, 0f, 90f));
                            c.Barra(Hueso.Objeto, Metal, r + new Vector3(0f, -0.27f, 0f), r + new Vector3(0f, 0.27f, 0f), 0.006f, 4);
                            c.Barra(Hueso.Objeto, Metal, r + new Vector3(0f, 0f, -0.27f), r + new Vector3(0f, 0f, 0.27f), 0.006f, 4);
                        }
                        c.Barra(Hueso.Objeto, c.Detalle, trasero, motor, 0.018f);
                        c.Barra(Hueso.Objeto, c.Detalle, trasero, bajoSilla, 0.018f);
                        c.Barra(Hueso.Objeto, c.Detalle, motor, bajoSilla, 0.022f);
                        c.Barra(Hueso.Objeto, c.Detalle, motor, cabezal, 0.022f);
                        c.Barra(Hueso.Objeto, c.Detalle, bajoSilla, cabezal, 0.02f);
                        c.Barra(Hueso.Objeto, Metal, cabezal, delantero, 0.018f);
                        c.Barra(Hueso.Objeto, Metal, cabezal, manubrio, 0.016f);
                        c.Barra(Hueso.Objeto, Negro, manubrio + new Vector3(-0.22f, 0f, 0f), manubrio + new Vector3(0.22f, 0f, 0f), 0.018f);
                        c.Caja(Hueso.Objeto, Negro, new Vector3(0f, -0.025f, 0f), new Vector3(0.09f, 0.045f, 0.22f), default, 0.015f);
                        c.Cilindro(Hueso.Objeto, Metal, motor, 0.09f, 0.03f, new Vector3(0f, 0f, 90f), 12);
                        c.AgarreI = c.AgarreD = new Vector3(0f, 0.02f, 0f);
                        break;
                    }
                case "libro":
                    {
                        for (int i = -1; i <= 1; i += 2)
                        {
                            var g = new Vector3(0f, 0f, -i * 14f);
                            c.Caja(Hueso.Objeto, c.Detalle, new Vector3(i * 0.085f, 0f, 0f), new Vector3(0.17f, 0.014f, 0.23f), g);
                            c.Caja(Hueso.Objeto, Blanco, new Vector3(i * 0.082f, 0.014f, 0f), new Vector3(0.155f, 0.014f, 0.21f), g);
                        }
                        c.AgarreI = new Vector3(-0.15f, 0f, -0.05f); c.AgarreD = new Vector3(0.15f, 0f, -0.05f);
                        // banco de plaza, a la altura de la cadera sentada
                        float asiento = c.LPierna - 0.46f * (c.LPierna - c.AltoPie) - 0.07f;
                        for (int i = 0; i < 3; i++) c.Caja(Hueso.Puesto, Verde, new Vector3(0f, asiento, -0.16f + i * 0.11f), new Vector3(1.4f, 0.035f, 0.09f));
                        for (int i = 0; i < 2; i++) c.Caja(Hueso.Puesto, Verde, new Vector3(0f, asiento + 0.2f + i * 0.14f, -0.26f), new Vector3(1.4f, 0.08f, 0.03f));
                        for (int i = -1; i <= 1; i += 2)
                        {
                            c.Barra(Hueso.Puesto, Negro, new Vector3(i * 0.62f, 0f, -0.2f), new Vector3(i * 0.62f, asiento + 0.4f, -0.29f), 0.025f);
                            c.Barra(Hueso.Puesto, Negro, new Vector3(i * 0.62f, 0f, 0.1f), new Vector3(i * 0.62f, asiento, 0.06f), 0.025f);
                        }
                        break;
                    }
                case "bocha":
                    c.Esfera(Hueso.Objeto, new Color(0.75f, 0.1f, 0.08f), new Vector3(0f, -0.035f, 0f), 0.075f, null, 12);
                    // cancha: tablones a los lados, bochin y bochas ya tiradas
                    c.Caja(Hueso.Puesto, Cancha, new Vector3(0f, 0.004f, 1.0f), new Vector3(1.1f, 0.008f, 2.6f));
                    for (int i = -1; i <= 1; i += 2) c.Caja(Hueso.Puesto, Madera, new Vector3(i * 0.58f, 0.06f, 1.0f), new Vector3(0.06f, 0.12f, 2.6f));
                    c.Esfera(Hueso.Puesto, Blanco, new Vector3(0.05f, 0.045f, 1.85f), 0.04f, null, 8);
                    c.Esfera(Hueso.Puesto, new Color(0.1f, 0.25f, 0.7f), new Vector3(-0.2f, 0.08f, 1.75f), 0.075f, null, 10);
                    c.Esfera(Hueso.Puesto, new Color(0.1f, 0.25f, 0.7f), new Vector3(0.3f, 0.08f, 2.05f), 0.075f, null, 10);
                    break;
            }
        }

        // Interpola entre claves (tiempo, valor) con rampa suave; la primera y la ultima deben coincidir para que sea ciclica.
        static readonly (float, Vector3)[] Curva0 = { (0f, new Vector3(0f, 0.125f, 0.21f)), (0.35f, new Vector3(0f, 0.125f, 0.21f)), (1.08f, new Vector3(0f, 0.47f, 0.247f)), (2.0f, new Vector3(0f, 0.655f, 0.25f)), (2.22f, new Vector3(0f, 0.87f, 0.234f)), (2.55f, new Vector3(0f, 1.03f, 0.02f)), (2.8f, new Vector3(0f, 1.03f, 0.02f)), (3.12f, new Vector3(0f, 0.87f, 0.234f)), (3.37f, new Vector3(0f, 0.655f, 0.25f)), (3.6f, new Vector3(0f, 0.4f, 0.223f)), (4f, new Vector3(0f, 0.125f, 0.21f)) };
        static readonly (float, Vector3)[] Curva1 = { (0f, new Vector3(0.015f, 0.70f, 0.13f)), (0.5f, new Vector3(0.015f, 0.70f, 0.13f)), (1.4f, new Vector3(0.03f, 1.05f, 0.04f)), (2.1f, new Vector3(0.03f, 1.05f, 0.04f)), (2.9f, new Vector3(0.42f, 0.76f, 0.02f)), (3.4f, new Vector3(0.42f, 0.76f, 0.02f)), (4f, new Vector3(0.015f, 0.70f, 0.13f)) };
        static readonly (float, Vector3)[] Curva2 = { (0f, new Vector3(0.14f, 0.55f, 0.2f)), (0.5f, new Vector3(0.14f, 0.55f, 0.2f)), (0.85f, new Vector3(0.33f, 0.58f, 0.07f)), (1.25f, new Vector3(0.32f, 0.7f, -0.08f)), (1.8f, new Vector3(0.17f, 0.95f, -0.08f)), (2.25f, new Vector3(0.08f, 1.08f, 0.17f)), (2.65f, new Vector3(0.07f, 0.8f, 0.38f)), (3.05f, new Vector3(-0.1f, 0.52f, 0.26f)), (3.4f, new Vector3(-0.12f, 0.5f, 0.24f)), (4f, new Vector3(0.14f, 0.55f, 0.2f)) };
        static readonly (float, Vector3)[] Curva3 = { (0f, new Vector3(-10f, -20f, 0f)), (0.5f, new Vector3(-10f, -20f, 0f)), (1.25f, new Vector3(-165f, -10f, 0f)), (1.8f, new Vector3(-225f, 0f, 0f)), (2.25f, new Vector3(-80f, 0f, 0f)), (2.65f, new Vector3(0f, -10f, 0f)), (3.05f, new Vector3(40f, -40f, 0f)), (3.4f, new Vector3(40f, -40f, 0f)), (4f, new Vector3(-10f, -20f, 0f)) };
        static readonly (float, Vector3)[] Curva4 = { (0f, new Vector3(-0.03f, 0.62f, 0.25f)), (0.6f, new Vector3(-0.04f, 0.55f, 0.22f)), (1.6f, new Vector3(-0.08f, 1.08f, 0.16f)), (2.1f, new Vector3(-0.1f, 0.95f, 0.18f)), (2.75f, new Vector3(-0.2f, 0.6f, 0.08f)), (4f, new Vector3(-0.03f, 0.62f, 0.25f)) };
        static readonly (float, Vector3)[] Curva5 = { (0f, new Vector3(25f, 14f, 100f)), (0.7f, new Vector3(25f, 14f, 100f)), (1.45f, new Vector3(-65f, 16f, 8f)), (2.0f, new Vector3(20f, 12f, 6f)), (2.6f, new Vector3(95f, 10f, 18f)), (3.1f, new Vector3(95f, 10f, 18f)), (4f, new Vector3(25f, 14f, 100f)) };
        static readonly (float, Vector3)[] Curva6 = { (0f, new Vector3(0.02f, 0.66f, 0.2f)), (0.7f, new Vector3(0.02f, 0.66f, 0.2f)), (1.4f, new Vector3(-0.2f, 0.58f, 0.2f)), (2.0f, new Vector3(-0.3f, 0.4f, 0.18f)), (3.0f, new Vector3(-0.22f, 0.52f, 0.02f)), (4f, new Vector3(0.02f, 0.66f, 0.2f)) };
        static Vector3 Claves(float t, params (float t, Vector3 v)[] k)
        {
            for (int i = 1; i < k.Length; i++)
                if (t <= k[i].t) return Vector3.Lerp(k[i - 1].v, k[i].v, Pose.Rampa(t, k[i - 1].t, k[i].t));
            return k[k.Length - 1].v;
        }

        // Golpe 0..1..0 que arranca en 'a' y dura 'd' segundos.
        static float Golpe(float t, float a, float d) { float u = (t - a) / d; if (u <= 0f || u >= 1f) return 0f; float s = Mathf.Sin(u * Mathf.PI); return s * s; }

        public override void Rutina(CuerpoCivil c, Pose p, float t)
        {
            float H = c.H;
            float tc = Mathf.Repeat(t, 4f);
            p.puesto = true;
            switch (c.Ficha.Rutina)
            {
                case "pegar_bolsa":
                    {
                        float u = Mathf.Repeat(t, 2f);
                        float jab = Golpe(u, 0f, 0.55f), directo = Golpe(u, 0.55f, 0.6f), gancho = Golpe(u, 1.2f, 0.75f);
                        float salto = Pose.Vaiven(t, 0.5f);
                        p.bajar = 0.08f + 0.06f * salto; p.pieI = new Vector3(-0.04f, 0f, 0.1f); p.pieD = new Vector3(0.05f, 0f, -0.1f);
                        p.inclinar = 10f + 6f * directo; p.girar = 18f * jab - 24f * directo + 22f * gancho; p.cabezaX = 6f;
                        p.ladear = 8f * Pose.Onda(t, 4f);
                        var mi = Vector3.Lerp(new Vector3(-0.07f, 0.77f, 0.15f), new Vector3(-0.02f, 0.74f, 0.4f), jab);
                        mi = Vector3.Lerp(mi, new Vector3(-0.2f, 0.73f, 0.24f), Mathf.Min(1f, gancho * 2f));
                        mi = Vector3.Lerp(mi, new Vector3(0.04f, 0.75f, 0.32f), Mathf.Max(0f, gancho * 2f - 1f));
                        var md = Vector3.Lerp(new Vector3(0.07f, 0.75f, 0.13f), new Vector3(0f, 0.72f, 0.42f), directo);
                        p.ManoI(mi.x, mi.y, mi.z); p.ManoD(md.x, md.y, md.z);
                        p.poloI = new Vector3(-1f, -0.6f, 0f); p.poloD = new Vector3(1f, -0.6f, 0f);
                        break;
                    }
                case "levantar_pesas":
                    {
                        float tb = Mathf.Repeat(t + 2.6f, 4f);                   // en t=0 la barra ya esta arriba
                        var barra = Claves(tb, Curva0);
                        float abajo = tb < 2f ? 1f - Pose.Rampa(tb, 0.41f, 1.11f) : Pose.Rampa(tb, 3.34f, 3.97f);
                        p.bajar = Mathf.Lerp(0.04f, 0.58f, abajo); p.inclinar = 48f * abajo - 5f * Golpe(tb, 2.3f, 0.8f);
                        p.cabezaX = -22f * abajo - 8f * Golpe(tb, 2.2f, 1.0f);
                        // envion en tijera: al empujar arriba abre las piernas, una adelante y otra atras
                        float tijera = Pose.Rampa(tb, 2.05f, 2.5f) * (1f - Pose.Rampa(tb, 2.85f, 3.35f));
                        p.pieI = new Vector3(-0.04f, 0.04f * Golpe(tb, 2.05f, 0.45f), 0.17f * tijera); p.pieD = new Vector3(0.04f, 0f, -0.15f * tijera);
                        p.bajar += 0.14f * tijera; p.caderaX = 0.025f * Pose.Onda(tb, 4f);
                        p.Objeto(barra, Vector3.zero); p.agarraI = p.agarraD = true;
                        p.poloI = new Vector3(-1f, -0.35f, -0.15f); p.poloD = new Vector3(1f, -0.35f, -0.15f);
                        break;
                    }
                case "hacer_yoga":
                    {
                        var m = Claves(tc, Curva1);
                        p.ManoI(-m.x, m.y, m.z); p.ManoD(m.x, m.y, m.z);
                        p.poloI = new Vector3(-1f, -0.3f, 0f); p.poloD = new Vector3(1f, -0.3f, 0f);
                        p.pieD = new Vector3(-0.075f, 0.2f, 0.03f); p.pieI = new Vector3(0.02f, 0f, 0f);
                        p.ladear = 4f * Pose.Onda(t, 4f); p.cabezaX = -14f * Golpe(tc, 0.7f, 2.0f); p.cabezaY = 7f * Pose.Onda(t, 4f, 0.25f);
                        p.Objeto(new Vector3(0f, -1f, 0f), Vector3.zero);
                        break;
                    }
                case "sacar_tenis":
                    {
                        // raqueta: preparar, armar detras de la cabeza, pegar arriba y terminar cruzada
                        var md = Claves(tc, Curva2);
                        var giro = Claves(tc, Curva3);
                        var mi = Claves(tc, Curva4);
                        p.ManoD(md.x, md.y, md.z); p.ManoI(mi.x, mi.y, mi.z);
                        p.poloD = new Vector3(0.7f, -1f, 0.15f); p.poloI = new Vector3(-1f, -0.5f, 0f);
                        float carga = Golpe(tc, 0.8f, 1.3f), pega = Golpe(tc, 1.9f, 1.1f);
                        p.bajar = 0.05f + 0.13f * carga; p.inclinar = -12f * carga + 22f * pega; p.girar = 30f * carga - 25f * pega; p.cabezaX = -20f * carga;
                        p.pieI = new Vector3(-0.03f, 0f, 0.09f); p.pieD = new Vector3(0.03f, 0f, -0.08f);
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero; p.objetoGiro = giro;
                        break;
                    }
                case "picar_basquet":
                    {
                        float lado = Mathf.Clamp(Pose.Onda(t, 4f) * 2.2f, -1f, 1f);        // -1 izquierda, +1 derecha
                        float rebote = Mathf.Abs(Mathf.Cos(t * Mathf.PI / 0.8f));
                        float rh = RadioBasquet / H;
                        var bola = new Vector3(0.2f * lado, rh + (0.43f - rh) * rebote, 0.2f);
                        p.bajar = 0.2f + 0.03f * rebote; p.inclinar = 22f; p.cabezaX = -12f; p.girar = 14f * lado; p.cabezaY = -10f * lado;
                        p.pieI = new Vector3(-0.07f, 0f, 0.03f); p.pieD = new Vector3(0.07f, 0f, -0.03f);
                        float wd = Pose.Rampa(lado, -0.6f, 0.6f);
                        float pica = 0.4f + 0.1f * rebote * rebote;
                        var md = Vector3.Lerp(new Vector3(0.24f, 0.6f, 0.14f), new Vector3(bola.x + 0.01f, pica + rh, 0.2f), wd);
                        var mi = Vector3.Lerp(new Vector3(bola.x - 0.01f, pica + rh, 0.2f), new Vector3(-0.24f, 0.6f, 0.14f), wd);
                        p.ManoI(mi.x, mi.y, mi.z); p.ManoD(md.x, md.y, md.z);
                        p.poloI = new Vector3(-1f, 0f, -0.5f); p.poloD = new Vector3(1f, 0f, -0.5f);
                        p.Objeto(bola, new Vector3(tc * 180f, 0f, 0f));
                        break;
                    }
                case "pedalear_bici":
                    {
                        float a = t * Mathf.PI * 2f / 1.333333f;
                        p.bajar = 0.08f; p.inclinar = 30f + 3f * Mathf.Sin(a); p.cabezaX = -20f; p.cabezaY = 16f * Pose.Onda(t, 4f); p.ladear = -4f + 3f * Mathf.Cos(a);
                        p.pieI = new Vector3(-0.09f, 0f, 0.04f);
                        p.pieD = new Vector3(0.035f, (0.24f + 0.12f * Mathf.Sin(a)) / H, (0.19f + 0.12f * Mathf.Cos(a)) / H);
                        var silla = new Vector3(0f, c.LPierna / H - 0.03f, -0.04f);
                        p.Objeto(silla, Vector3.zero);
                        var man = silla + new Vector3(0f, 0.13f, 0.52f) / H;
                        p.ManoI(man.x - 0.18f / H, man.y, man.z); p.ManoD(man.x + 0.18f / H, man.y, man.z);
                        p.puesto = false;
                        break;
                    }
                case "leer_banco":
                    {
                        p.Sentado(0.45f, 0.2f); p.pieI.x = -0.02f; p.pieD.x = 0.02f;
                        float pasa = Golpe(tc, 2.6f, 1.3f);
                        float av = Pose.Rampa(tc, 2.8f, 3.6f);
                        p.inclinar = 4f + 4f * Pose.Onda(t, 4f);
                        p.cabezaX = 22f - 24f * Golpe(tc, 0.9f, 1.4f); p.cabezaY = 11f * Pose.Onda(t, 2f) * (1f - Golpe(tc, 0.9f, 1.4f)) + 25f * Golpe(tc, 0.9f, 1.4f);
                        var libro = new Vector3(0f, 0.45f + 0.015f * Pose.Onda(t, 4f), 0.22f);
                        p.Objeto(libro, new Vector3(-38f, 0f, 0f));
                        p.agarraI = true;
                        var quieta = libro + new Vector3(0.15f, -0.02f, -0.05f) / H;
                        var hoja = libro + new Vector3(Mathf.Lerp(0.14f, -0.08f, av), 0.1f, 0.02f) / H;
                        var md = Vector3.Lerp(quieta, hoja, Mathf.Min(1f, pasa * 1.4f));
                        p.ManoD(md.x, md.y, md.z);
                        p.poloI = new Vector3(-1f, -0.7f, 0f); p.poloD = new Vector3(1f, -0.7f, 0f);
                        break;
                    }
                case "tirar_bocha":
                    {
                        float agacha = Pose.Rampa(tc, 1.0f, 1.9f) * (1f - Pose.Rampa(tc, 2.4f, 3.2f));
                        p.bajar = 0.05f + 0.34f * agacha; p.inclinar = 6f + 34f * agacha; p.cabezaX = -12f * agacha; p.cabezaY = 9f * Golpe(tc, 2.8f, 1.1f);
                        p.pieI = new Vector3(-0.02f, 0f, 0.13f * agacha); p.pieD = new Vector3(0.02f, 0f, -0.08f * agacha);
                        // brazo que tira: pendulo por angulos (adelante, abrir, codo)
                        var tiro = Claves(tc, Curva5);
                        p.adelanteD = tiro.x; p.abrirD = tiro.y; p.codoD = tiro.z;
                        var mi = Claves(tc, Curva6);
                        p.ManoI(mi.x, mi.y, mi.z);
                        p.poloI = new Vector3(-1f, -0.4f, -0.1f);
                        if (tc >= 2.0f && tc < 3.4f)
                        {
                            // la bocha sale de la mano y rueda hasta arrimar al bochin
                            float k = Mathf.Clamp01((tc - 2.0f) / 1.35f); k = 1f - (1f - k) * (1f - k);
                            var sale = new Vector3(0.15f, 0.2f, 0.24f); var llega = new Vector3(0.08f, 0.1f / H, 1.7f / H);
                            p.Objeto(Vector3.Lerp(sale, llega, k), new Vector3(k * 360f, 0f, 0f));
                        }
                        else { p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero; }
                        break;
                    }
            }
        }
    }
}
