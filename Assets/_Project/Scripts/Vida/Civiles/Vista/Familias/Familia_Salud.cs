using UnityEngine;

namespace SP.Vida.Gente
{
    // Salud y rescate.
    [FamiliaVida("salud", "civiles")]
    public sealed class Familia_Salud : FamiliaCivil
    {
        static readonly Color Metal = new Color(0.62f, 0.65f, 0.7f), Negro = new Color(0.08f, 0.08f, 0.09f), Blanco = new Color(0.93f, 0.93f, 0.9f),
            Rojo = new Color(0.8f, 0.12f, 0.08f), Madera = new Color(0.5f, 0.33f, 0.18f), Soga = new Color(0.9f, 0.6f, 0.15f);

        public override void Vestir(CuerpoCivil c)
        {
            float H = c.H;
            switch (c.Ficha.Objeto)
            {
                case "venda":
                    c.Cilindro(Hueso.Objeto, Blanco, Vector3.zero, 0.05f, 0.08f, new Vector3(0f, 0f, 90f), 10);
                    c.Caja(Hueso.Objeto, Blanco, new Vector3(0f, -0.09f, 0.02f), new Vector3(0.07f, 0.14f, 0.008f));
                    // paciente: un banco y un brazo apoyado
                    c.Caja(Hueso.Puesto, Madera, new Vector3(0f, H * 0.47f, 0.52f), new Vector3(0.5f, 0.05f, 0.3f));
                    c.Cilindro(Hueso.Puesto, Madera, new Vector3(0f, H * 0.23f, 0.52f), 0.04f, H * 0.46f);
                    c.Capsula(Hueso.Puesto, new Color(0.75f, 0.55f, 0.42f), new Vector3(0f, H * 0.52f, 0.45f), 0.045f, 0.4f, new Vector3(0f, 0f, 90f));
                    break;
                case "estetoscopio":
                    c.Barra(Hueso.Columna2, Negro, new Vector3(-0.07f, c.LTorso * 0.5f, c.ProfTorso * 0.3f), new Vector3(-0.04f, c.LTorso * 0.1f, c.ProfTorso * 0.56f), 0.009f);
                    c.Barra(Hueso.Columna2, Negro, new Vector3(0.07f, c.LTorso * 0.5f, c.ProfTorso * 0.3f), new Vector3(-0.04f, c.LTorso * 0.1f, c.ProfTorso * 0.56f), 0.009f);
                    c.Cilindro(Hueso.Objeto, Metal, Vector3.zero, 0.035f, 0.022f, new Vector3(90f, 0f, 0f), 10);
                    break;
                case "maletin":
                    c.Caja(Hueso.Objeto, Rojo, new Vector3(0f, -0.14f, 0f), new Vector3(0.13f, 0.22f, 0.34f), default, 0.02f);
                    c.Caja(Hueso.Objeto, Blanco, new Vector3(0.07f, -0.14f, 0f), new Vector3(0.006f, 0.12f, 0.035f));
                    c.Caja(Hueso.Objeto, Blanco, new Vector3(0.07f, -0.14f, 0f), new Vector3(0.006f, 0.035f, 0.12f));
                    c.Caja(Hueso.Objeto, Negro, new Vector3(0f, -0.01f, 0f), new Vector3(0.025f, 0.025f, 0.14f));
                    c.Capsula(Hueso.Puesto, new Color(0.3f, 0.35f, 0.5f), new Vector3(0f, 0.11f, 0.46f), 0.11f, 0.7f, new Vector3(0f, 0f, 90f));
                    c.Esfera(Hueso.Puesto, new Color(0.75f, 0.55f, 0.42f), new Vector3(0.45f, 0.11f, 0.46f), 0.1f);
                    break;
                case "lanza":
                    c.Cono(Hueso.Objeto, Metal, new Vector3(0f, 0f, 0.3f), 0.05f, 0.025f, 0.34f, new Vector3(90f, 0f, 0f));
                    c.Cilindro(Hueso.Objeto, Rojo, Vector3.zero, 0.042f, 0.3f, new Vector3(90f, 0f, 0f));
                    c.Barra(Hueso.Objeto, new Color(0.75f, 0.7f, 0.55f), new Vector3(0f, 0f, -0.15f), new Vector3(0.12f, -0.45f, -0.5f), 0.04f);
                    c.Caja(Hueso.Objeto, Negro, new Vector3(0f, -0.07f, 0.08f), new Vector3(0.03f, 0.1f, 0.04f));
                    c.AgarreI = new Vector3(0f, -0.04f, 0.13f); c.AgarreD = new Vector3(0f, -0.04f, -0.08f);
                    for (int i = 0; i < 5; i++) c.Esfera(Hueso.Puesto, new Color(1f, 0.35f + i * 0.09f, 0.05f), new Vector3(-0.5f + i * 0.25f, 0.14f, 2.1f), 0.14f, new Vector3(0.8f, 1.8f, 0.8f), 7);
                    break;
                case "cuerda":
                    for (int i = 0; i < 4; i++) c.Aro(Hueso.Objeto, Soga, new Vector3(i * 0.015f, -0.06f, 0f), 0.11f - i * 0.006f, 0.022f, new Vector3(0f, 0f, 80f));
                    c.Barra(Hueso.Puesto, Soga, new Vector3(0f, H * 0.5f, 0.3f), new Vector3(0f, H * 0.3f, 1.6f), 0.016f);
                    c.Cilindro(Hueso.Puesto, Madera, new Vector3(0f, H * 0.18f, 1.65f), 0.07f, H * 0.36f);
                    break;
                case "camilla":
                    // origen = manija, a la altura de las manos
                    c.Caja(Hueso.Objeto, Blanco, new Vector3(0f, -0.06f, 0.62f), new Vector3(0.52f, 0.08f, 1.0f), default, 0.02f);
                    c.Caja(Hueso.Objeto, Rojo, new Vector3(0f, 0.0f, 0.98f), new Vector3(0.4f, 0.09f, 0.24f), default, 0.03f);
                    for (int i = -1; i <= 1; i += 2)
                    {
                        c.Barra(Hueso.Objeto, Metal, new Vector3(i * 0.22f, 0f, 0f), new Vector3(i * 0.22f, -0.06f, 0.14f), 0.017f);
                        for (int j = 0; j < 2; j++)
                        {
                            float z = 0.25f + j * 0.75f;
                            c.Barra(Hueso.Objeto, Metal, new Vector3(i * 0.22f, -0.08f, z), new Vector3(i * 0.22f, -c.LPierna + 0.07f, z), 0.018f);
                            c.Cilindro(Hueso.Objeto, Negro, new Vector3(i * 0.22f, -c.LPierna + 0.045f, z), 0.06f, 0.035f, new Vector3(0f, 0f, 90f));
                        }
                    }
                    c.AgarreI = new Vector3(-0.22f, 0f, 0f); c.AgarreD = new Vector3(0.22f, 0f, 0f);
                    break;
                case "frasco":
                    c.Cilindro(Hueso.Objeto, Madera, new Vector3(0f, -0.04f, 0f), 0.018f, 0.16f);
                    c.Esfera(Hueso.Objeto, Madera, new Vector3(0f, -0.12f, 0f), 0.03f, null, 8);
                    c.Caja(Hueso.Puesto, Madera, new Vector3(0f, H * 0.5f, 0.4f), new Vector3(0.62f, 0.05f, 0.36f));
                    c.Caja(Hueso.Puesto, Madera * 0.8f, new Vector3(0f, H * 0.24f, 0.4f), new Vector3(0.56f, H * 0.48f, 0.04f));
                    c.Cono(Hueso.Puesto, Blanco, new Vector3(0.05f, H * 0.56f, 0.36f), 0.06f, 0.1f, 0.09f);
                    for (int i = 0; i < 3; i++) c.Cilindro(Hueso.Puesto, i == 1 ? Rojo : new Color(0.25f, 0.55f, 0.3f), new Vector3(-0.24f + i * 0.08f, H * 0.6f, 0.5f), 0.03f, 0.14f);
                    break;
                case "binoculares":
                    for (int i = -1; i <= 1; i += 2)
                    {
                        c.Cilindro(Hueso.Objeto, Negro, new Vector3(i * 0.04f, 0f, 0f), 0.035f, 0.11f, new Vector3(90f, 0f, 0f), 10);
                        c.Cilindro(Hueso.Objeto, Metal, new Vector3(i * 0.04f, 0f, 0.06f), 0.039f, 0.02f, new Vector3(90f, 0f, 0f), 10);
                    }
                    c.Caja(Hueso.Objeto, Negro, Vector3.zero, new Vector3(0.04f, 0.02f, 0.05f));
                    c.AgarreI = new Vector3(-0.07f, -0.02f, 0f); c.AgarreD = new Vector3(0.07f, -0.02f, 0f);
                    // silla alta de guardavidas detras
                    for (int i = -1; i <= 1; i += 2) c.Barra(Hueso.Puesto, Madera, new Vector3(i * 0.55f, 0f, -0.5f), new Vector3(i * 0.3f, H * 0.9f, -0.5f), 0.03f);
                    c.Caja(Hueso.Puesto, Rojo, new Vector3(0f, H * 0.9f, -0.5f), new Vector3(0.7f, 0.05f, 0.35f));
                    break;
            }
        }

        public override void Rutina(CuerpoCivil c, Pose p, float t)
        {
            float H = c.H;
            p.puesto = true;
            switch (c.Ficha.Rutina)
            {
                case "vendar":
                    {
                        float a = t * Mathf.PI * 2f / 1.0f;
                        p.inclinar = 16f + 4f * Pose.Onda(t, 4f); p.cabezaX = 18f; p.cabezaY = 9f * Pose.Onda(t, 4f);
                        p.ManoI(-0.05f, 0.57f, 0.22f);
                        p.ManoD(0.03f + 0.07f * Mathf.Cos(a), 0.57f + 0.065f * Mathf.Sin(a), 0.23f);
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero;
                        break;
                    }
                case "auscultar":
                    {
                        // tres puntos del pecho del paciente, con pausa en cada uno
                        float k = Pose.Ciclo(t, 3f) * 3f; int i = Mathf.Min(2, (int)k); float u = Pose.Rampa(k - i, 0.65f, 1f);
                        Vector2 P(int n) => n % 3 == 0 ? new Vector2(-0.08f, 0.70f) : n % 3 == 1 ? new Vector2(0.09f, 0.66f) : new Vector2(0.02f, 0.55f);
                        var q = Vector2.Lerp(P(i), P(i + 1), u);
                        p.inclinar = 20f; p.ladear = 7f * Pose.Onda(t, 3f); p.cabezaY = 14f * Pose.Onda(t, 3f, 0.25f); p.cabezaX = 8f;
                        p.ManoD(q.x, q.y, 0.27f);
                        p.ManoI(-0.09f, (c.AltoHombro + c.LCuello + c.HCabeza * 0.45f) / H, 0.09f); p.poloI = new Vector3(-1f, -0.5f, 0f);
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = new Vector3(0f, 0f, 0.015f);
                        break;
                    }
                case "rcp":
                    {
                        float s = Pose.Vaiven(t, 0.6f);
                        p.Arrodillado();
                        p.inclinar = 34f + 13f * s; p.cabezaX = 20f - 6f * s;
                        float y = 0.27f - 0.075f * s;
                        p.ManoI(-0.012f, y, 0.26f); p.ManoD(0.012f, y + 0.015f, 0.26f); p.poloI = new Vector3(-1f, 0f, 0f); p.poloD = new Vector3(1f, 0f, 0f);
                        p.objeto = true; p.objetoPos = new Vector3(-0.28f, 0.13f, 0.1f);
                        break;
                    }
                case "manguera":
                    {
                        float s = Pose.Onda(t, 4f);
                        p.bajar = 0.14f; p.pieI = new Vector3(-0.05f, 0f, 0.11f); p.pieD = new Vector3(0.05f, 0f, -0.1f);
                        p.inclinar = 9f + 3f * Pose.Onda(t, 0.8f); p.girar = 34f * s; p.cabezaY = 8f * s;
                        float g = 30f * s;
                        var dir = Quaternion.Euler(0f, g, 0f) * Vector3.forward;
                        var pos = new Vector3(0f, 0.53f, 0f) + dir * 0.2f;
                        pos.y += 0.035f * Pose.Onda(t, 2f);
                        p.Objeto(pos, new Vector3(-6f + 9f * Pose.Onda(t, 2f, 0.3f), g, 0f));
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-1f, -0.6f, 0f); p.poloD = new Vector3(1f, -0.6f, -0.4f);
                        break;
                    }
                case "tirar_cuerda":
                    {
                        float a = Pose.Ciclo(t, 2f), b = Mathf.Repeat(a + 0.5f, 1f);
                        Vector3 Mano(float u, float lado) => u < 0.6f
                            ? Vector3.Lerp(new Vector3(0.02f * lado, 0.52f, 0.34f), new Vector3(0.06f * lado, 0.49f, 0.06f), u / 0.6f)
                            : Vector3.Lerp(new Vector3(0.06f * lado, 0.49f, 0.06f), new Vector3(0.02f * lado, 0.52f, 0.34f), (u - 0.6f) / 0.4f) + Vector3.up * 0.05f * Mathf.Sin((u - 0.6f) / 0.4f * Mathf.PI);
                        var i = Mano(a, -1f); var d = Mano(b, 1f);
                        p.bajar = 0.17f; p.pieI = new Vector3(0f, 0f, 0.13f); p.pieD = new Vector3(0f, 0f, -0.09f);
                        p.inclinar = -10f + 9f * Pose.Onda(t, 1f); p.girar = 10f * Pose.Onda(t, 2f); p.cabezaX = 6f;
                        p.ManoI(i.x, i.y, i.z); p.ManoD(d.x, d.y, d.z);
                        break;
                    }
                case "llevar_camilla":
                    {
                        float s = Pose.Onda(t, 2f);
                        p.inclinar = 12f + 8f * s; p.bajar = 0.07f + 0.03f * s; p.cabezaY = 25f * Pose.Onda(t, 4f); p.cabezaX = -6f;
                        p.pieI = new Vector3(0f, 0.035f * Mathf.Max(0f, Pose.Onda(t, 1f)), 0.03f + 0.04f * Pose.Onda(t, 2f));
                        p.pieD = new Vector3(0f, 0.035f * Mathf.Max(0f, -Pose.Onda(t, 1f)), -0.03f - 0.04f * Pose.Onda(t, 2f));
                        p.Objeto(new Vector3(0f, c.LPierna / H + 0.01f, 0.24f + 0.07f * s), Vector3.zero);
                        p.agarraI = p.agarraD = true; p.puesto = false;
                        break;
                    }
                case "majar":
                    {
                        float a = t * Mathf.PI * 2f / 0.8f;
                        p.inclinar = 8f; p.cabezaX = 16f + 5f * Pose.Onda(t, 1.6f); p.ladear = 5f * Pose.Onda(t, 4f); p.girar = 10f * Pose.Onda(t, 4f); p.cabezaY = 10f * Pose.Onda(t, 4f);
                        p.ManoI(-0.05f, 0.56f, 0.21f);
                        p.ManoD(0.035f + 0.035f * Mathf.Cos(a), 0.67f + 0.02f * Mathf.Sin(a * 2f), 0.23f + 0.035f * Mathf.Sin(a));
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero;
                        break;
                    }
                case "vigilar":
                    {
                        float giro = 42f * Pose.Onda(t, 4f);
                        float ojos = (c.AltoHombro + c.LCuello + c.HCabeza * 0.52f) / H;
                        var dir = Quaternion.Euler(0f, giro, 0f) * Vector3.forward;
                        p.girar = giro * 0.7f; p.cabezaY = giro * 0.3f; p.caderaGiro = giro * 0.2f; p.cabezaX = -3f;
                        float r = c.HCabeza * 0.5f / H;
                        p.Objeto(new Vector3(0f, ojos, 0f) + dir * (r + 0.04f), new Vector3(0f, giro, 0f));
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-1f, -0.8f, 0f); p.poloD = new Vector3(1f, -0.8f, 0f);
                        break;
                    }
            }
        }
    }
}
