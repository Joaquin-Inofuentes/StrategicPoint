using UnityEngine;

namespace SP.Vida.Gente
{
    // Campo y granja. Casi todos los puestos van girados hacia la izquierda del civil para que la camara (35 grados) vea el oficio.
    [FamiliaVida("campo", "civiles")]
    public sealed class Familia_Campo : FamiliaCivil
    {
        static readonly Color Metal = new Color(0.62f, 0.65f, 0.7f), Hierro = new Color(0.25f, 0.27f, 0.3f), Negro = new Color(0.08f, 0.08f, 0.09f),
            Blanco = new Color(0.93f, 0.93f, 0.9f), Rojo = new Color(0.75f, 0.15f, 0.1f), Madera = new Color(0.5f, 0.33f, 0.18f),
            Clara = new Color(0.78f, 0.6f, 0.36f), Soga = new Color(0.8f, 0.66f, 0.38f), Tierra = new Color(0.34f, 0.22f, 0.13f),
            Verde = new Color(0.3f, 0.6f, 0.22f), Maiz = new Color(0.95f, 0.76f, 0.15f), Lana = new Color(0.94f, 0.92f, 0.84f), Rosa = new Color(0.9f, 0.62f, 0.62f);

        const float YawOrdene = -62f, YawEsquila = -40f, YawHacha = -48f, YawColmena = -52f;

        static Vector3 R(float yaw, float x, float y, float z) => Quaternion.Euler(0f, yaw, 0f) * new Vector3(x, y, z);

        // Piezas del puesto en un marco girado 'yaw' (metros).
        static void Bloque(CuerpoCivil c, float yaw, Color col, Vector3 pos, Vector3 tam, float bisel = 0f) =>
            c.Caja(Hueso.Puesto, col, R(yaw, pos.x, pos.y, pos.z), tam, new Vector3(0f, yaw, 0f), bisel);
        static void Palo(CuerpoCivil c, float yaw, Color col, Vector3 a, Vector3 b, float radio) =>
            c.Barra(Hueso.Puesto, col, R(yaw, a.x, a.y, a.z), R(yaw, b.x, b.y, b.z), radio);
        static void Bola(CuerpoCivil c, float yaw, Color col, Vector3 pos, float radio, Vector3? escala = null) =>
            c.Esfera(Hueso.Puesto, col, R(yaw, pos.x, pos.y, pos.z), radio, escala, 8);

        static void Gallina(CuerpoCivil c, Vector3 pos, float mira, Color col)
        {
            Vector3 P(float x, float y, float z) => pos + R(mira, x, y, z);
            c.Esfera(Hueso.Puesto, col, P(0f, 0.15f, 0f), 0.1f, new Vector3(0.85f, 0.9f, 1.1f), 8);
            c.Esfera(Hueso.Puesto, col, P(0f, 0.25f, 0.1f), 0.055f, null, 8);
            c.Caja(Hueso.Puesto, Rojo, P(0f, 0.31f, 0.1f), new Vector3(0.015f, 0.045f, 0.06f), new Vector3(0f, mira, 0f));
            c.Caja(Hueso.Puesto, Maiz, P(0f, 0.24f, 0.17f), new Vector3(0.025f, 0.025f, 0.05f), new Vector3(0f, mira, 0f));
            c.Caja(Hueso.Puesto, col * 0.8f, P(0f, 0.22f, -0.13f), new Vector3(0.03f, 0.13f, 0.07f), new Vector3(-30f, mira, 0f));
            for (int i = -1; i <= 1; i += 2) c.Barra(Hueso.Puesto, Maiz, P(i * 0.035f, 0f, 0f), P(i * 0.035f, 0.08f, 0f), 0.009f);
        }

        public override void Vestir(CuerpoCivil c)
        {
            float H = c.H;
            switch (c.Ficha.Objeto)
            {
                case "balde":
                    {
                        // origen = manija
                        c.Cono(Hueso.Objeto, Metal, new Vector3(0f, -0.165f, 0f), 0.085f, 0.115f, 0.21f, default, 12);
                        c.Cilindro(Hueso.Objeto, Blanco, new Vector3(0f, -0.062f, 0f), 0.105f, 0.012f, default, 12);
                        c.Barra(Hueso.Objeto, Hierro, new Vector3(-0.11f, -0.07f, 0f), Vector3.zero, 0.008f);
                        c.Barra(Hueso.Objeto, Hierro, new Vector3(0.11f, -0.07f, 0f), Vector3.zero, 0.008f);
                        c.AgarreI = new Vector3(-0.08f, -0.015f, 0f); c.AgarreD = new Vector3(0.08f, -0.015f, 0f);
                        // tarro lechero a la espalda
                        float zt = -c.ProfTorso * 0.5f - 0.13f;
                        c.Cilindro(Hueso.Columna2, Metal, new Vector3(0f, c.LTorso * 0.1f, zt), 0.13f, 0.38f, default, 12);
                        c.Cono(Hueso.Columna2, Metal, new Vector3(0f, c.LTorso * 0.1f + 0.23f, zt), 0.13f, 0.065f, 0.08f, default, 12);
                        c.Cilindro(Hueso.Columna2, Hierro, new Vector3(0f, c.LTorso * 0.1f + 0.3f, zt), 0.08f, 0.06f, default, 12);
                        for (int i = -1; i <= 1; i += 2) c.Barra(Hueso.Columna2, Madera, new Vector3(i * 0.09f, c.LTorso * 0.5f, zt + 0.1f), new Vector3(i * 0.1f, c.LTorso * 0.1f, c.ProfTorso * 0.54f), 0.014f);
                        float y = YawOrdene;
                        // banquito
                        Bloque(c, y, Madera, new Vector3(0f, H * 0.19f, -0.05f), new Vector3(0.3f, 0.05f, 0.26f), 0.01f);
                        for (int i = -1; i <= 1; i += 2) Palo(c, y, Madera, new Vector3(i * 0.14f, 0f, -0.08f), new Vector3(i * 0.08f, H * 0.18f, -0.05f), 0.022f);
                        // vaca de costado, a tamaño real: 1,45 m a la cruz, panza a 0,6 m y 1,6 m de cuerpo (con 0,25 de radio parecia aplastada)
                        float z = H * 0.3f + 0.38f;
                        c.Capsula(Hueso.Puesto, Blanco, R(y, 0.05f, 1.02f, z), 0.42f, 1.6f, new Vector3(0f, y, 90f), 12);
                        Bola(c, y, Negro, new Vector3(-0.3f, 1.14f, z - 0.29f), 0.19f, new Vector3(1.2f, 0.9f, 1f));
                        Bola(c, y, Negro, new Vector3(0.42f, 1.06f, z - 0.29f), 0.18f, new Vector3(1.1f, 1.1f, 1f));
                        Bola(c, y, Rosa, new Vector3(0f, H * 0.42f, H * 0.3f + 0.07f), 0.13f, new Vector3(1.2f, 0.85f, 1f));
                        for (int i = -1; i <= 1; i += 2) Palo(c, y, Rosa, new Vector3(i * 0.055f, H * 0.4f, H * 0.29f), new Vector3(i * 0.065f, H * 0.33f, H * 0.28f), 0.018f);
                        for (int i = -1; i <= 1; i += 2)
                            for (int k = -1; k <= 1; k += 2) Palo(c, y, Blanco, new Vector3(0.05f + i * 0.55f, 0f, z + k * 0.22f), new Vector3(0.05f + i * 0.55f, 0.8f, z + k * 0.22f), 0.08f);
                        Palo(c, y, Blanco, new Vector3(-0.68f, 1.12f, z), new Vector3(-0.92f, 1.3f, z), 0.17f);   // cuello
                        Bloque(c, y, Blanco, new Vector3(-1.08f, 1.32f, z), new Vector3(0.42f, 0.34f, 0.3f), 0.08f);
                        Bloque(c, y, Rosa, new Vector3(-1.3f, 1.24f, z), new Vector3(0.1f, 0.18f, 0.24f), 0.03f);
                        for (int i = -1; i <= 1; i += 2) Palo(c, y, Clara, new Vector3(-1.0f, 1.46f, z + i * 0.11f), new Vector3(-1.04f, 1.58f, z + i * 0.23f), 0.025f);
                        Palo(c, y, Negro, new Vector3(0.88f, 1.2f, z), new Vector3(1.0f, 0.55f, z), 0.025f);
                        break;
                    }
                case "tijera_esquilar":
                    {
                        for (int i = -1; i <= 1; i += 2)
                        {
                            c.Barra(Hueso.Objeto, Metal, new Vector3(i * 0.012f, 0f, 0f), new Vector3(i * 0.05f, -0.02f, 0.22f), 0.014f, 4);
                            c.Aro(Hueso.Objeto, Rojo, new Vector3(i * 0.035f, 0f, -0.03f), 0.03f, 0.009f);
                        }
                        float y = YawEsquila, z = H * 0.29f + 0.06f, top = H * 0.29f;
                        Bloque(c, y, Madera, new Vector3(0f, top, z), new Vector3(0.82f, 0.05f, 0.42f));
                        for (int i = -1; i <= 1; i += 2)
                            for (int k = -1; k <= 1; k += 2) Palo(c, y, Madera, new Vector3(i * 0.36f, 0f, z + k * 0.17f), new Vector3(i * 0.36f, top, z + k * 0.17f), 0.025f);
                        for (int i = 0; i < 3; i++) Bola(c, y, Lana, new Vector3(-0.18f + i * 0.18f, top + 0.19f, z), 0.17f);
                        Bloque(c, y, Hierro, new Vector3(0.34f, top + 0.25f, z - 0.03f), new Vector3(0.18f, 0.17f, 0.16f), 0.05f);
                        for (int i = -1; i <= 1; i += 2) Bloque(c, y, Hierro, new Vector3(0.32f, top + 0.33f, z - 0.03f + i * 0.12f), new Vector3(0.05f, 0.04f, 0.1f));
                        for (int i = -1; i <= 1; i += 2) Bloque(c, y, Blanco, new Vector3(0.435f, top + 0.27f, z - 0.03f + i * 0.04f), new Vector3(0.012f, 0.03f, 0.03f));
                        // vellon cortado en el piso
                        for (int i = 0; i < 3; i++) Bola(c, y, Lana * 0.92f, new Vector3(0.45f + i * 0.13f, 0.06f, z + 0.1f + (i % 2) * 0.12f), 0.11f, new Vector3(1.2f, 0.6f, 1f));
                        break;
                    }
                case "bolsa_semillas":
                    c.Esfera(Hueso.Objeto, new Color(0.72f, 0.58f, 0.34f), new Vector3(0.03f, -0.07f, 0f), 0.14f, new Vector3(0.85f, 1.05f, 1.15f), 10);
                    c.Aro(Hueso.Objeto, Madera, new Vector3(0.03f, 0.04f, 0f), 0.1f, 0.022f);
                    c.Esfera(Hueso.Objeto, Maiz, new Vector3(0.03f, 0.03f, 0f), 0.08f, new Vector3(1f, 0.45f, 1f), 8);
                    for (int i = -1; i <= 1; i += 2)
                        c.Barra(Hueso.Columna2, Madera, new Vector3(c.AnchoCadera * 0.55f, -c.LTorso * 0.45f, i * c.ProfTorso * 0.56f),
                            new Vector3(-c.AnchoTorso * 0.4f, c.LTorso * 0.5f, i * c.ProfTorso * 0.4f), 0.015f);
                    for (int s = -2; s <= 2; s++)
                    {
                        float x = s * 0.36f - 0.1f;
                        c.Caja(Hueso.Puesto, Tierra, new Vector3(x, 0.02f, 0.35f), new Vector3(0.17f, 0.045f, 1.3f), default, 0.02f);
                        if (s < 0) for (int k = 0; k < 4; k++) c.Cono(Hueso.Puesto, Verde, new Vector3(x, 0.09f, -0.1f + k * 0.3f), 0.045f, 0.005f, 0.11f, default, 6);
                    }
                    for (int i = 0; i < 12; i++)
                    {
                        float a = i / 11f;
                        c.Caja(Hueso.Puesto, Maiz, new Vector3(-0.55f + 1.1f * a, H * 0.2f + 0.2f * Mathf.Sin(a * 9f), 0.55f + 0.18f * Mathf.Sin(a * 3.14f)), Vector3.one * 0.028f);
                    }
                    break;
                case "arado":
                    {
                        // origen = entre las dos manceras, a la altura de las manos; la reja toca el piso
                        float piso = -(c.LPierna + 0.02f * H);
                        for (int i = -1; i <= 1; i += 2)
                        {
                            c.Barra(Hueso.Objeto, Madera, new Vector3(i * 0.22f, 0f, -0.03f), new Vector3(i * 0.06f, piso + 0.16f, 0.5f), 0.028f);
                            c.Cilindro(Hueso.Objeto, Negro, new Vector3(i * 0.22f, 0f, 0f), 0.034f, 0.11f, new Vector3(0f, 0f, 90f));
                        }
                        c.Barra(Hueso.Objeto, Madera, new Vector3(0f, piso + 0.2f, 0.45f), new Vector3(0f, piso + 0.34f, 0.98f), 0.045f);
                        c.Caja(Hueso.Objeto, Hierro, new Vector3(0f, piso + 0.09f, 0.55f), new Vector3(0.05f, 0.18f, 0.16f), new Vector3(25f, 0f, 0f), 0.01f);
                        c.Caja(Hueso.Objeto, Metal, new Vector3(0f, piso + 0.035f, 0.62f), new Vector3(0.2f, 0.07f, 0.22f), default, 0.02f);
                        c.Cilindro(Hueso.Objeto, Hierro, new Vector3(0f, piso + 0.15f, 1.0f), 0.15f, 0.05f, new Vector3(0f, 0f, 90f), 12);
                        c.AgarreI = new Vector3(-0.22f, 0f, 0f); c.AgarreD = new Vector3(0.22f, 0f, 0f);
                        for (int s = -1; s <= 1; s++) c.Caja(Hueso.Puesto, Tierra, new Vector3(s * 0.34f, 0.025f, 0.55f), new Vector3(0.16f, 0.06f, 1.7f), default, 0.025f);
                        for (int i = 0; i < 6; i++) c.Esfera(Hueso.Puesto, Tierra * 1.2f, new Vector3((i % 2 == 0 ? -1f : 1f) * 0.17f, 0.04f, 0.2f + i * 0.17f), 0.05f, null, 6);
                        break;
                    }
                case "lata_maiz":
                    c.Cilindro(Hueso.Objeto, Metal, Vector3.zero, 0.085f, 0.15f, default, 12);
                    c.Cilindro(Hueso.Objeto, Rojo, Vector3.zero, 0.088f, 0.07f, default, 12);
                    c.Esfera(Hueso.Objeto, Maiz, new Vector3(0f, 0.075f, 0f), 0.075f, new Vector3(1f, 0.45f, 1f), 8);
                    c.AgarreI = new Vector3(-0.085f, -0.03f, 0f);
                    Gallina(c, new Vector3(0.66f, 0f, 0.3f), -100f, Blanco);
                    Gallina(c, new Vector3(0.22f, 0f, 0.82f), 195f, new Color(0.72f, 0.36f, 0.16f));
                    Gallina(c, new Vector3(-0.52f, 0f, 0.35f), 110f, new Color(0.22f, 0.2f, 0.22f));
                    for (int i = 0; i < 12; i++) c.Caja(Hueso.Puesto, Maiz, new Vector3(0.05f + 0.3f * Mathf.Cos(i * 2.4f), 0.01f, 0.38f + 0.18f * Mathf.Sin(i * 1.7f)), new Vector3(0.028f, 0.018f, 0.028f));
                    break;
                case "hacha":
                    {
                        // origen = mano derecha sobre el mango; la cabeza queda hacia +Z, filo hacia -Y
                        c.Barra(Hueso.Objeto, Clara, new Vector3(0f, 0f, -0.3f), new Vector3(0f, 0f, 0.56f), 0.024f);
                        c.Caja(Hueso.Objeto, Hierro, new Vector3(0f, -0.04f, 0.52f), new Vector3(0.055f, 0.15f, 0.11f), default, 0.012f);
                        c.Caja(Hueso.Objeto, Metal, new Vector3(0f, -0.14f, 0.52f), new Vector3(0.025f, 0.07f, 0.16f), default, 0.006f);
                        c.AgarreD = Vector3.zero; c.AgarreI = new Vector3(0f, 0f, -0.2f);
                        float y = YawHacha, z = H * 0.23f + 0.45f;
                        c.Cilindro(Hueso.Puesto, Madera, R(y, 0f, 0.2f, z), 0.2f, 0.4f, default, 12);
                        c.Cilindro(Hueso.Puesto, Clara, R(y, 0f, 0.405f, z), 0.18f, 0.015f, default, 12);
                        c.Cilindro(Hueso.Puesto, Clara, R(y, 0f, 0.52f, z), 0.09f, 0.22f, default, 8);
                        for (int i = 0; i < 5; i++)
                            c.Cilindro(Hueso.Puesto, i % 2 == 0 ? Madera : Clara, R(y, -0.75f + (i % 3) * 0.02f, 0.08f + (i / 3) * 0.14f, z - 0.3f + (i % 3) * 0.15f + (i / 3) * 0.07f), 0.07f, 0.4f, new Vector3(0f, y, 90f));
                        break;
                    }
                case "ahumador":
                    {
                        c.Cilindro(Hueso.Objeto, Metal, new Vector3(0f, -0.04f, 0.04f), 0.065f, 0.17f, default, 10);
                        c.Cono(Hueso.Objeto, Hierro, new Vector3(0f, 0.08f, 0.08f), 0.065f, 0.02f, 0.11f, new Vector3(35f, 0f, 0f));
                        c.Caja(Hueso.Objeto, Rojo, new Vector3(0f, -0.04f, -0.05f), new Vector3(0.09f, 0.14f, 0.06f), default, 0.01f);
                        c.Esfera(Hueso.Objeto, Blanco * 0.85f, new Vector3(0f, 0.17f, 0.17f), 0.04f, null, 6);
                        float y = YawColmena, z = H * 0.27f + 0.28f;
                        Bloque(c, y, Madera, new Vector3(0f, 0.09f, z), new Vector3(0.56f, 0.18f, 0.4f));
                        for (int i = 0; i < 2; i++)
                        {
                            Bloque(c, y, i == 0 ? new Color(0.35f, 0.65f, 0.8f) : Maiz, new Vector3(0f, 0.31f + i * 0.25f, z), new Vector3(0.48f, 0.24f, 0.38f), 0.012f);
                            Bloque(c, y, Negro, new Vector3(0f, 0.24f + i * 0.25f, z - 0.195f), new Vector3(0.16f, 0.025f, 0.01f));
                        }
                        Bloque(c, y, Blanco, new Vector3(0f, 0.72f, z), new Vector3(0.56f, 0.06f, 0.46f), 0.012f);
                        for (int i = 0; i < 9; i++)
                            Bola(c, y, i % 3 == 0 ? Negro : Maiz, new Vector3(0.42f * Mathf.Cos(i * 2.3f), H * 0.6f + 0.2f * Mathf.Sin(i * 1.3f), z - 0.1f + 0.2f * Mathf.Sin(i * 2.9f)), 0.02f);
                        break;
                    }
                case "lazo":
                    {
                        // origen = mano; la armada cuelga en -Y y al rodar el objeto queda horizontal para revolear
                        c.Aro(Hueso.Objeto, Soga * 0.85f, new Vector3(0f, -0.04f, 0f), 0.07f, 0.02f, new Vector3(0f, 0f, 90f));
                        c.Barra(Hueso.Objeto, Soga, Vector3.zero, new Vector3(0f, -0.2f, 0f), 0.014f);
                        c.Aro(Hueso.Objeto, Soga, new Vector3(0f, -0.39f, 0f), 0.19f, 0.022f, new Vector3(0f, 0f, 90f));
                        // poncho y bombacha
                        float t = c.LTorso, w = c.AnchoHombros;
                        c.Cono(Hueso.Columna2, c.Detalle, new Vector3(0f, t * 0.12f, 0f), w * 0.7f, w * 0.2f, t * 0.82f, default, 8);
                        c.Cono(Hueso.Columna2, Blanco, new Vector3(0f, t * -0.16f, 0f), w * 0.652f, w * 0.605f, t * 0.07f, default, 8);
                        foreach (var muslo in new[] { Hueso.MusloI, Hueso.MusloD })
                            c.Esfera(muslo, c.Pantalon, new Vector3(0f, -c.LMuslo * 0.75f, 0f), 0.085f, new Vector3(1f, 1.9f, 1f), 8);
                        c.Caja(Hueso.Cadera, Metal, new Vector3(0f, 0.065f * H, -c.ProfTorso * 0.62f), new Vector3(0.3f, 0.045f, 0.03f), new Vector3(0f, 0f, 20f));
                        // palenque y ternero
                        for (int i = -1; i <= 1; i += 2) c.Barra(Hueso.Puesto, Madera, new Vector3(-0.85f, 0f, 0.3f + i * 0.45f), new Vector3(-0.85f, 0.75f, 0.3f + i * 0.45f), 0.05f);
                        c.Barra(Hueso.Puesto, Madera, new Vector3(-0.85f, 0.65f, -0.2f), new Vector3(-0.85f, 0.65f, 0.8f), 0.04f);
                        break;
                    }
            }
        }

        // Gira la postura entera (cadera, pies, manos, codos y objeto) para trabajar mirando a 'yaw'.
        static void Orientar(CuerpoCivil c, Pose p, float yaw)
        {
            p.caderaGiro = yaw;
            var n = new Vector3(c.AnchoCadera * 0.3f / c.H, 0f, 0f);
            var q = Quaternion.Euler(0f, yaw, 0f);
            p.pieI = q * (p.pieI - n) + n; p.pieD = q * (p.pieD + n) - n;
            p.manoI = q * p.manoI; p.manoD = q * p.manoD; p.poloI = q * p.poloI; p.poloD = q * p.poloD;
            var z = q * new Vector3(0f, 0f, p.caderaZ); p.caderaX += z.x; p.caderaZ = z.z;
            if (p.objeto && !p.objetoEnManoD && !p.objetoEnManoI) { p.objetoPos = q * p.objetoPos; p.objetoGiro = (q * Quaternion.Euler(p.objetoGiro)).eulerAngles; }
        }

        public override void Rutina(CuerpoCivil c, Pose p, float t)
        {
            float H = c.H;
            p.puesto = true;
            switch (c.Ficha.Rutina)
            {
                case "ordenar_vaca":
                    {
                        float s = Pose.Onda(t, 1f);
                        p.Sentado(0.45f, 0.17f);
                        p.pieI.x -= 0.07f; p.pieD.x += 0.07f;
                        p.inclinar = 20f + 4f * Pose.Onda(t, 4f); p.ladear = 6f * s; p.cabezaX = 6f; p.cabezaY = 28f * Mathf.Max(0f, Pose.Onda(t, 4f));
                        p.ManoI(-0.045f, 0.34f + 0.06f * s, 0.27f); p.ManoD(0.045f, 0.34f - 0.06f * s, 0.27f);
                        p.Objeto(new Vector3(0f, 0.272f / H, 0.27f), Vector3.zero);
                        Orientar(c, p, YawOrdene);
                        break;
                    }
                case "esquilar_oveja":
                    {
                        // pasadas largas por el lomo, con el chasquido corto de la tijera
                        float k = Pose.Vaiven(t, 2f), j = Pose.Onda(t, 0.5f);
                        p.bajar = 0.1f; p.pieI = new Vector3(-0.05f, 0f, 0.07f); p.pieD = new Vector3(0.05f, 0f, -0.06f);
                        p.inclinar = 28f + 7f * k; p.girar = 14f - 28f * k; p.cabezaX = 16f; p.cabezaY = 8f - 16f * k;
                        p.ManoI(-0.16f, 0.47f, 0.24f);
                        p.ManoD(0.15f - 0.19f * k, 0.485f + 0.012f * j + 0.03f * k, 0.2f + 0.08f * k);
                        p.Objeto(Vector3.zero, new Vector3(20f, -30f - 40f * k, 14f * j)); p.objetoEnManoD = true;
                        Orientar(c, p, YawEsquila);
                        break;
                    }
                case "sembrar_voleo":
                    {
                        // la mano carga en la bolsa, abre el brazo en abanico hacia el frente y vuelve
                        float k = Pose.Ciclo(t, 2f);
                        Vector3 bolsa = new Vector3(0.14f, 0.53f, 0.08f), fuera = new Vector3(0.34f, 0.66f, 0.12f), frente = new Vector3(-0.08f, 0.73f, 0.31f);
                        Vector3 m = k < 0.3f ? Vector3.Lerp(bolsa, fuera, Pose.Rampa(k, 0f, 0.3f))
                            : k < 0.65f ? Vector3.Lerp(fuera, frente, Pose.Rampa(k, 0.3f, 0.65f)) + Vector3.forward * 0.12f * Mathf.Sin((k - 0.3f) / 0.35f * Mathf.PI)
                            : Vector3.Lerp(frente, bolsa, Pose.Rampa(k, 0.65f, 1f));
                        p.ManoD(m.x, m.y, m.z); p.poloD = new Vector3(1f, -0.6f, -0.4f);
                        float g = Pose.Onda(t, 2f, 0.12f);
                        p.girar = 16f * g; p.cabezaY = 14f * g; p.inclinar = 6f; p.caderaX = 0.012f * Pose.Onda(t, 4f);
                        p.pieI = new Vector3(0f, 0.04f * Mathf.Max(0f, Pose.Onda(t, 2f)), 0.05f);
                        p.pieD = new Vector3(0f, 0.04f * Mathf.Max(0f, -Pose.Onda(t, 2f)), -0.03f);
                        p.adelanteI = 12f * g; p.abrirI = 16f; p.codoI = 35f;
                        break;
                    }
                case "arar_surco":
                    {
                        // tironea el arado: empuja, se traba, levanta la mancera y vuelve a clavar
                        float s = Pose.Onda(t, 1.333f), a = Pose.Vaiven(t, 4f);
                        p.inclinar = 15f + 9f * s; p.bajar = 0.12f + 0.05f * a; p.ladear = 8f * Pose.Onda(t, 2f); p.cabezaX = -12f; p.cabezaY = 10f * Pose.Onda(t, 4f);
                        p.pieI = new Vector3(-0.04f, 0.03f * Mathf.Max(0f, Pose.Onda(t, 2f)), 0.03f + 0.06f * Pose.Onda(t, 2f, 0.25f));
                        p.pieD = new Vector3(0.04f, 0.03f * Mathf.Max(0f, -Pose.Onda(t, 2f)), -0.09f - 0.03f * Pose.Onda(t, 2f, 0.25f));
                        p.Objeto(new Vector3(0.03f * Pose.Onda(t, 2f), c.LPierna / H + 0.02f + 0.025f * a, 0.24f + 0.06f * s), new Vector3(0f, 0f, 7f * Pose.Onda(t, 2f)));
                        p.agarraI = p.agarraD = true;
                        break;
                    }
                case "dar_maiz_gallinas":
                    {
                        // tres punados por cada cuatro segundos, de la lata hacia un lado; se agacha a mirar
                        float k = Pose.Ciclo(t, 1.333f);
                        Vector3 lata = new Vector3(-0.08f, 0.55f, 0.18f);
                        Vector3 dentro = lata + new Vector3(0.03f, 0.1f, 0.01f), tiro = new Vector3(0.36f, 0.6f, 0.2f);
                        float u = Pose.Rampa(k, 0.1f, 0.55f) - Pose.Rampa(k, 0.62f, 1f);
                        var m = Vector3.Lerp(dentro, tiro, u) + new Vector3(0f, 0.03f, 0.1f) * Mathf.Sin(u * Mathf.PI);
                        float a = Pose.Vaiven(t, 4f);
                        p.bajar = 0.02f + 0.2f * a; p.inclinar = 5f + 16f * a; p.cabezaX = 10f + 10f * a; p.cabezaY = 30f * Pose.Onda(t, 4f); p.girar = -8f + 22f * u;
                        p.Objeto(lata + Vector3.down * (p.bajar * 0.35f), new Vector3(8f, 0f, 0f)); p.agarraI = true; p.poloI = new Vector3(-1f, -0.6f, -0.3f);
                        p.ManoD(m.x, m.y - p.bajar * 0.35f, m.z); p.poloD = new Vector3(1f, -0.7f, -0.3f);
                        break;
                    }
                case "partir_lena":
                    {
                        // sube lento, descarga, queda clavada un instante y destraba
                        float k = Pose.Ciclo(t, 2f);
                        float alza = k < 0.55f ? Pose.Rampa(k, 0f, 0.52f) : 1f - Pose.Rampa(k, 0.55f, 0.78f);
                        var pos = Vector3.Lerp(new Vector3(0.02f, 0.5f, 0.23f), new Vector3(0.05f, 0.84f, 0.09f), alza) + new Vector3(0f, 0f, 0.07f) * Mathf.Sin(alza * Mathf.PI);
                        p.Objeto(pos, new Vector3(Mathf.Lerp(34f, -112f, alza), 0f, 0f)); p.agarraI = p.agarraD = true;
                        p.poloI = new Vector3(-1f, -0.4f, 0f); p.poloD = new Vector3(1f, -0.4f, 0f);
                        p.inclinar = Mathf.Lerp(32f, -9f, alza); p.bajar = 0.04f + 0.14f * (1f - alza); p.cabezaX = 14f - 14f * alza;
                        p.pieI = new Vector3(-0.07f, 0f, 0.07f); p.pieD = new Vector3(0.07f, 0f, -0.05f);
                        Orientar(c, p, YawHacha);
                        break;
                    }
                case "ahumar_colmena":
                    {
                        // humea en ochos sobre la colmena bombeando el fuelle y espanta abejas con la otra mano
                        float w = t * Mathf.PI * 0.5f, bombeo = Pose.Onda(t, 0.8f);
                        float aleteo = Pose.Onda(t, 0.8f, 0.25f), espanta = Pose.Vaiven(t, 4f);
                        p.inclinar = 13f + 9f * Mathf.Sin(w * 2f); p.cabezaX = 14f - 10f * espanta; p.cabezaY = -18f * espanta; p.girar = 10f * Mathf.Sin(w);
                        p.ManoD(0.06f + 0.14f * Mathf.Sin(w), 0.55f + 0.06f * Mathf.Sin(w * 2f) + 0.012f * bombeo, 0.25f);
                        var lado = Vector3.Lerp(new Vector3(-0.19f, 0.52f, 0.14f), new Vector3(-0.19f + 0.07f * aleteo, 0.82f, 0.18f), espanta);
                        lado += new Vector3(-0.08f, 0f, 0.13f) * Mathf.Sin(espanta * Mathf.PI);
                        p.ManoI(lado.x, lado.y, lado.z); p.poloI = new Vector3(-1f, -0.8f, 0f);
                        p.Objeto(Vector3.zero, new Vector3(12f + 14f * bombeo, -20f * Mathf.Sin(w), 0f)); p.objetoEnManoD = true;
                        Orientar(c, p, YawColmena);
                        break;
                    }
                case "revolear_lazo":
                    {
                        float a = t * Mathf.PI * 2f;
                        float alto = (c.Ficha.Alto * 1.04f) / H;
                        p.ManoD(0.14f + 0.055f * Mathf.Sin(a), alto + 0.015f * Mathf.Cos(a), 0.02f + 0.055f * Mathf.Cos(a));
                        p.poloD = new Vector3(1f, 0f, 0.2f);
                        p.ManoI(-0.14f, 0.52f, 0.14f);
                        p.girar = -12f + 9f * Mathf.Sin(a) + 14f * Pose.Onda(t, 4f); p.ladear = -5f + 5f * Mathf.Cos(a);
                        p.inclinar = 3f; p.cabezaX = -8f; p.cabezaY = 14f * Pose.Onda(t, 4f);
                        p.bajar = 0.09f + 0.03f * Pose.Onda(t, 1f);
                        p.pieI = new Vector3(-0.08f, 0f, 0.08f); p.pieD = new Vector3(0.08f, 0f, -0.06f);
                        p.Objeto(Vector3.zero, new Vector3(0f, Mathf.Repeat(t * 360f, 360f), 100f)); p.objetoEnManoD = true;
                        break;
                    }
            }
        }
    }
}
