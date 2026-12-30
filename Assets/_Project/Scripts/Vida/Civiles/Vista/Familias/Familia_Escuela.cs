using UnityEngine;

namespace SP.Vida.Gente
{
    // Escuela y culto.
    [FamiliaVida("escuela", "civiles")]
    public sealed class Familia_Escuela : FamiliaCivil
    {
        static readonly Color Metal = new Color(0.62f, 0.65f, 0.7f), Negro = new Color(0.08f, 0.08f, 0.09f), Blanco = new Color(0.94f, 0.94f, 0.9f),
            Rojo = new Color(0.75f, 0.12f, 0.1f), Azul = new Color(0.15f, 0.4f, 0.75f), Verde = new Color(0.22f, 0.55f, 0.25f), Oro = new Color(0.86f, 0.68f, 0.2f),
            Madera = new Color(0.5f, 0.33f, 0.18f), Pizarra = new Color(0.1f, 0.24f, 0.17f), Papel = new Color(0.9f, 0.85f, 0.68f);

        public override void Vestir(CuerpoCivil c)
        {
            float H = c.H, r = c.HCabeza * 0.5f, t = c.LTorso, w = c.AnchoTorso, d = c.ProfTorso;
            switch (c.Ficha.Objeto)
            {
                case "puntero":
                    c.Cilindro(Hueso.Objeto, Madera, new Vector3(0f, 0.3f, 0f), 0.017f, 0.9f);
                    c.Esfera(Hueso.Objeto, Rojo, new Vector3(0f, 0.77f, 0f), 0.04f, null, 8);
                    c.AgarreD = Vector3.zero;
                    // pizarron con caballete, atras y a su derecha para no taparla
                    c.Caja(Hueso.Puesto, Madera, new Vector3(0.66f, H * 0.75f, -0.3f), new Vector3(0.9f, 0.8f, 0.05f));
                    c.Caja(Hueso.Puesto, Pizarra, new Vector3(0.66f, H * 0.75f, -0.265f), new Vector3(0.82f, 0.72f, 0.03f));
                    for (int i = -1; i <= 1; i += 2) c.Barra(Hueso.Puesto, Madera, new Vector3(0.66f + i * 0.38f, 0f, -0.33f), new Vector3(0.66f + i * 0.38f, H * 0.55f, -0.3f), 0.03f);
                    c.Caja(Hueso.Puesto, Blanco, new Vector3(0.62f, H * 0.87f, -0.246f), new Vector3(0.45f, 0.03f, 0.006f));
                    c.Caja(Hueso.Puesto, Blanco, new Vector3(0.66f, H * 0.79f, -0.246f), new Vector3(0.55f, 0.022f, 0.006f));
                    c.Caja(Hueso.Puesto, Blanco, new Vector3(0.55f, H * 0.71f, -0.246f), new Vector3(0.3f, 0.022f, 0.006f));
                    c.Aro(Hueso.Puesto, Blanco, new Vector3(0.82f, H * 0.64f, -0.246f), 0.1f, 0.02f, new Vector3(90f, 0f, 0f));
                    break;
                case "campana":
                    // origen = mango; la boca de la campana cuelga
                    c.Cilindro(Hueso.Objeto, Madera, Vector3.zero, 0.022f, 0.13f);
                    c.Cono(Hueso.Objeto, Oro, new Vector3(0f, -0.14f, 0f), 0.11f, 0.04f, 0.16f);
                    c.Cilindro(Hueso.Objeto, Oro * 0.8f, new Vector3(0f, -0.22f, 0f), 0.12f, 0.025f, default, 10);
                    c.Esfera(Hueso.Objeto, Negro, new Vector3(0f, -0.245f, 0f), 0.028f, null, 8);
                    // porton de la escuela a un costado
                    for (int i = 0; i < 5; i++) c.Cilindro(Hueso.Puesto, Negro, new Vector3(-0.95f + i * 0.13f, H * 0.4f, 0.35f), 0.015f, H * 0.8f);
                    c.Caja(Hueso.Puesto, Negro, new Vector3(-0.69f, H * 0.7f, 0.35f), new Vector3(0.6f, 0.04f, 0.04f));
                    c.Caja(Hueso.Puesto, Negro, new Vector3(-0.69f, H * 0.15f, 0.35f), new Vector3(0.6f, 0.04f, 0.04f));
                    break;
                case "mapa":
                    c.Caja(Hueso.Objeto, new Color(0.45f, 0.72f, 0.88f), Vector3.zero, new Vector3(0.44f, 0.34f, 0.012f));
                    for (int i = -1; i <= 1; i += 2)
                    {
                        float z = i * 0.009f;
                        c.Caja(Hueso.Objeto, Verde, new Vector3(-0.13f, 0.05f, z), new Vector3(0.14f, 0.12f, 0.006f), new Vector3(0f, 0f, 20f), 0.002f);
                        c.Caja(Hueso.Objeto, Oro, new Vector3(-0.09f, -0.08f, z), new Vector3(0.07f, 0.13f, 0.006f), new Vector3(0f, 0f, -15f), 0.002f);
                        c.Caja(Hueso.Objeto, Verde, new Vector3(0.12f, 0.06f, z), new Vector3(0.18f, 0.09f, 0.006f), new Vector3(0f, 0f, -8f), 0.002f);
                        c.Caja(Hueso.Objeto, Rojo, new Vector3(0.1f, -0.05f, z), new Vector3(0.09f, 0.1f, 0.006f), new Vector3(0f, 0f, 10f), 0.002f);
                    }
                    for (int i = -1; i <= 1; i += 2) c.Cilindro(Hueso.Objeto, Madera, new Vector3(i * 0.23f, 0f, 0f), 0.018f, 0.38f);
                    c.AgarreI = new Vector3(-0.22f, -0.04f, 0f); c.AgarreD = new Vector3(0.22f, -0.04f, 0f);
                    break;
                case "libros":
                    for (int i = 0; i < 4; i++)
                    {
                        var tapa = i == 0 ? Rojo : i == 1 ? Azul : i == 2 ? Verde : Oro;
                        float x = (i % 2) * 0.025f - 0.012f, y = i * 0.075f;
                        c.Caja(Hueso.Objeto, tapa, new Vector3(x, y, 0f), new Vector3(0.28f - i * 0.02f, 0.07f, 0.2f), default, 0.008f);
                        c.Caja(Hueso.Objeto, Papel, new Vector3(x, y, 0.008f), new Vector3(0.282f - i * 0.02f, 0.048f, 0.188f));
                    }
                    c.AgarreI = new Vector3(-0.13f, 0f, 0f); c.AgarreD = new Vector3(0.13f, 0f, 0f);
                    // chal tejido sobre los hombros
                    c.Cono(Hueso.Columna2, c.Detalle * 0.85f, new Vector3(0f, t * 0.34f, 0f), c.AnchoHombros * 0.78f, c.AnchoHombros * 0.2f, t * 0.55f, default, 10);
                    // estanteria, atras y a su derecha
                    for (int i = -1; i <= 1; i += 2) c.Caja(Hueso.Puesto, Madera, new Vector3(0.68f + i * 0.4f, H * 0.52f, -0.28f), new Vector3(0.05f, H * 1.04f, 0.26f));
                    for (int k = 0; k < 4; k++)
                    {
                        float y = H * (0.08f + k * 0.29f);
                        c.Caja(Hueso.Puesto, Madera, new Vector3(0.68f, y, -0.28f), new Vector3(0.8f, 0.04f, 0.26f));
                        if (k == 3) continue;
                        for (int j = 0; j < 6; j++)
                        {
                            float alto = 0.22f + ((j + k) % 3) * 0.035f;
                            var col = (j + k) % 4 == 0 ? Azul : (j + k) % 4 == 1 ? Verde : (j + k) % 4 == 2 ? Oro : Rojo;
                            c.Caja(Hueso.Puesto, col, new Vector3(0.38f + j * 0.12f, y + 0.02f + alto * 0.5f, -0.26f), new Vector3(0.08f, alto, 0.18f));
                        }
                    }
                    break;
                case "matraz":
                    c.Cilindro(Hueso.Objeto, Metal, new Vector3(0f, 0.06f, 0f), 0.032f, 0.14f, default, 10);
                    c.Cono(Hueso.Objeto, new Color(0.35f, 1f, 0.45f), new Vector3(0f, -0.08f, 0f), 0.13f, 0.038f, 0.18f, default, 12);
                    c.Esfera(Hueso.Objeto, new Color(0.7f, 1f, 0.75f), new Vector3(0.02f, 0.17f, 0f), 0.032f, null, 8);
                    c.AgarreI = new Vector3(-0.09f, -0.09f, 0f); c.AgarreD = new Vector3(0.09f, -0.09f, 0f);
                    c.Caja(Hueso.Puesto, new Color(0.25f, 0.27f, 0.3f), new Vector3(0f, H * 0.47f, 0.6f), new Vector3(0.9f, 0.05f, 0.4f));
                    for (int i = -1; i <= 1; i += 2) c.Caja(Hueso.Puesto, Metal, new Vector3(i * 0.4f, H * 0.23f, 0.6f), new Vector3(0.05f, H * 0.46f, 0.34f));
                    for (int i = 0; i < 4; i++)
                    {
                        var col = i == 0 ? Rojo : i == 1 ? Azul : i == 2 ? Oro : Verde;
                        c.Cilindro(Hueso.Puesto, col, new Vector3(-0.32f + i * 0.09f, H * 0.53f, 0.66f), 0.025f, 0.16f);
                    }
                    c.Cilindro(Hueso.Puesto, Metal, new Vector3(0.24f, H * 0.51f, 0.58f), 0.05f, 0.08f);
                    c.Cono(Hueso.Puesto, new Color(1f, 0.55f, 0.1f), new Vector3(0.24f, H * 0.57f, 0.58f), 0.035f, 0.002f, 0.1f);
                    break;
                case "breviario":
                    c.Caja(Hueso.Objeto, new Color(0.45f, 0.07f, 0.08f), Vector3.zero, new Vector3(0.07f, 0.23f, 0.17f), default, 0.008f);
                    c.Caja(Hueso.Objeto, Oro, new Vector3(0.037f, 0.01f, 0f), new Vector3(0.006f, 0.13f, 0.025f));
                    c.Caja(Hueso.Objeto, Oro, new Vector3(0.037f, 0.035f, 0f), new Vector3(0.006f, 0.025f, 0.085f));
                    // sotana recta hasta los tobillos, alzacuello y cruz al pecho
                    c.Cono(Hueso.Cadera, c.Ropa, new Vector3(0f, -c.LPierna * 0.44f, 0f), c.AnchoCadera * 0.66f, c.AnchoCadera * 0.55f, c.LPierna * 0.88f, default, 12);
                    c.Cilindro(Hueso.Cuello, Blanco, new Vector3(0f, c.LCuello * 0.75f, 0f), 0.04f * H, 0.022f * H, default, 10);
                    c.Caja(Hueso.Columna2, Oro, new Vector3(0f, t * 0.22f, d * 0.56f), new Vector3(0.016f * H, 0.085f * H, 0.012f));
                    c.Caja(Hueso.Columna2, Oro, new Vector3(0f, t * 0.27f, d * 0.56f), new Vector3(0.055f * H, 0.016f * H, 0.012f));
                    // altar con cruz y velas, a sus espaldas
                    c.Caja(Hueso.Puesto, Blanco, new Vector3(0f, H * 0.47f, -0.66f), new Vector3(1.25f, 0.06f, 0.4f));
                    c.Caja(Hueso.Puesto, Madera, new Vector3(0f, H * 0.23f, -0.66f), new Vector3(1.1f, H * 0.46f, 0.3f));
                    c.Caja(Hueso.Puesto, Oro, new Vector3(0f, H * 0.74f, -0.72f), new Vector3(0.08f, H * 0.52f, 0.05f));
                    c.Caja(Hueso.Puesto, Oro, new Vector3(0f, H * 0.9f, -0.72f), new Vector3(0.46f, 0.08f, 0.05f));
                    for (int i = -1; i <= 1; i += 2)
                    {
                        c.Cilindro(Hueso.Puesto, Papel, new Vector3(i * 0.52f, H * 0.58f, -0.66f), 0.025f, 0.3f);
                        c.Cono(Hueso.Puesto, new Color(1f, 0.6f, 0.15f), new Vector3(i * 0.52f, H * 0.58f + 0.19f, -0.66f), 0.025f, 0.002f, 0.08f);
                    }
                    break;
                case "rosario":
                    for (int i = 0; i < 12; i++)
                    {
                        float a = i * Mathf.PI * 2f / 12f;
                        c.Esfera(Hueso.Objeto, Madera, new Vector3(Mathf.Sin(a) * 0.055f, -0.09f + Mathf.Cos(a) * 0.09f, 0.02f), 0.015f, null, 6);
                    }
                    c.Caja(Hueso.Objeto, Oro, new Vector3(0f, -0.23f, 0.02f), new Vector3(0.018f, 0.09f, 0.012f));
                    c.Caja(Hueso.Objeto, Oro, new Vector3(0f, -0.215f, 0.02f), new Vector3(0.055f, 0.018f, 0.012f));
                    // toca blanca y pechera
                    c.Caja(Hueso.Cabeza, Blanco, new Vector3(0f, r * 1.6f, r * 0.78f), new Vector3(r * 1.35f, r * 0.24f, r * 0.3f), default, r * 0.08f);
                    for (int i = -1; i <= 1; i += 2) c.Caja(Hueso.Cabeza, Blanco, new Vector3(i * r * 0.84f, r * 0.9f, r * 0.45f), new Vector3(r * 0.2f, r * 1.3f, r * 0.3f), default, r * 0.06f);
                    c.Caja(Hueso.Columna2, Blanco, new Vector3(0f, t * 0.38f, d * 0.54f), new Vector3(w * 0.7f, t * 0.24f, 0.02f * H), default, 0.006f * H);
                    // velo largo por la espalda y habito recto
                    c.Caja(Hueso.Columna2, c.Detalle, new Vector3(0f, t * 0.12f, -d * 0.62f), new Vector3(w * 0.92f, t * 0.95f, 0.03f * H), new Vector3(9f, 0f, 0f), 0.01f * H);
                    c.Cono(Hueso.Cadera, c.Ropa, new Vector3(0f, -c.LPierna * 0.4f, 0f), c.AnchoCadera * 0.7f, c.AnchoCadera * 0.55f, c.LPierna * 0.8f, default, 8);
                    c.AgarreI = new Vector3(-0.035f, -0.02f, 0f); c.AgarreD = new Vector3(0.035f, -0.02f, 0f);
                    // candelero de velas
                    c.Caja(Hueso.Puesto, Negro, new Vector3(0f, H * 0.36f, 0.68f), new Vector3(0.6f, 0.04f, 0.2f));
                    c.Cilindro(Hueso.Puesto, Negro, new Vector3(0f, H * 0.18f, 0.68f), 0.03f, H * 0.36f);
                    for (int i = -2; i <= 2; i++)
                    {
                        c.Cilindro(Hueso.Puesto, Papel, new Vector3(i * 0.12f, H * 0.36f + 0.08f, 0.68f), 0.022f, 0.12f);
                        c.Cono(Hueso.Puesto, new Color(1f, 0.6f, 0.15f), new Vector3(i * 0.12f, H * 0.36f + 0.175f, 0.68f), 0.022f, 0.002f, 0.07f);
                    }
                    break;
                case "batuta":
                    c.Cilindro(Hueso.Objeto, Madera, new Vector3(0f, 0f, 0.02f), 0.018f, 0.08f, new Vector3(90f, 0f, 0f));
                    c.Cilindro(Hueso.Objeto, Blanco, new Vector3(0f, 0f, 0.24f), 0.01f, 0.38f, new Vector3(90f, 0f, 0f));
                    // faldones del frac
                    for (int i = -1; i <= 1; i += 2) c.Caja(Hueso.Cadera, c.Detalle, new Vector3(i * c.AnchoCadera * 0.27f, -c.LPierna * 0.2f, -d * 0.62f), new Vector3(c.AnchoCadera * 0.4f, c.LPierna * 0.46f, 0.018f * H), new Vector3(10f, 0f, i * 5f), 0.005f);
                    // atril con partitura
                    c.Cilindro(Hueso.Puesto, Negro, new Vector3(0f, H * 0.27f, 0.6f), 0.018f, H * 0.54f);
                    c.Cilindro(Hueso.Puesto, Negro, new Vector3(0f, 0.015f, 0.6f), 0.18f, 0.03f, default, 10);
                    c.Caja(Hueso.Puesto, Negro, new Vector3(0f, H * 0.56f, 0.6f), new Vector3(0.5f, 0.32f, 0.025f), new Vector3(30f, 0f, 0f));
                    c.Caja(Hueso.Puesto, Blanco, new Vector3(0f, H * 0.565f, 0.585f), new Vector3(0.42f, 0.27f, 0.012f), new Vector3(30f, 0f, 0f));
                    break;
            }
        }

        // Recorre puntos clave a lo largo de un ciclo de 'T' segundos, con arranque y frenada suaves en cada tramo.
        static readonly Vector3[] Curva0 = { new Vector3(0.24f, 0.82f, 0.08f), new Vector3(0.28f, 0.74f, 0.06f), new Vector3(0.25f, 0.66f, 0.07f), new Vector3(0.16f, 0.58f, 0.17f) };
        static readonly Vector3[] Curva1 = { new Vector3(0.36f, 0.93f, -0.15f), new Vector3(0.52f, 0.8f, -0.15f), new Vector3(0.38f, 0.69f, -0.15f), new Vector3(0.34f, 0.3f, 0.25f) };
        static readonly Vector3[] Curva2 = { new Vector3(0.09f, 0.6f, 0.19f), new Vector3(0.29f, 0.88f, 0.02f), new Vector3(0.09f, 0.6f, 0.19f), new Vector3(0.27f, 0.4f, 0.05f) };
        static readonly Vector3[] Curva3 = { new Vector3(0.08f, 0.93f, 0.28f), new Vector3(0.08f, 0.6f, 0.3f), new Vector3(0.08f, 0.77f, 0.29f), new Vector3(-0.07f, 0.77f, 0.28f), new Vector3(0.3f, 0.77f, 0.24f) };
        static Vector3 Claves(float t, float T, params Vector3[] k)
        {
            float x = Pose.Ciclo(t, T) * k.Length;
            int i = Mathf.Min(k.Length - 1, (int)x);
            return Vector3.Lerp(k[i], k[(i + 1) % k.Length], Pose.Rampa(x - i, 0.1f, 0.9f));
        }

        public override void Rutina(CuerpoCivil c, Pose p, float t)
        {
            float H = c.H;
            p.puesto = true;
            switch (c.Ficha.Rutina)
            {
                case "explicar_pizarron":
                    {
                        // tres renglones del pizarron (atras, a la derecha) y despues se vuelve hacia la clase
                        float u = Pose.Ciclo(t, 4f) * 4f;
                        float clase = Pose.Rampa(u, 2.4f, 3.1f) * (1f - Pose.Rampa(u, 3.4f, 4f));
                        var mano = Claves(t, 4f, Curva0);
                        var punta = Claves(t, 4f, Curva1);
                        p.girar = 30f * (1f - clase) - 14f * clase; p.cabezaY = 32f * (1f - clase) - 12f * clase; p.cabezaX = -8f * (1f - clase);
                        p.inclinar = 3f + 4f * Pose.Onda(t, 2f);
                        p.ManoD(mano.x, mano.y, mano.z); p.poloD = new Vector3(1f, -1f, 0f);
                        p.ManoI(-0.2f + 0.06f * clase, 0.5f + 0.2f * clase, 0.06f + 0.16f * clase);
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero;
                        p.objetoGiro = Quaternion.FromToRotation(Vector3.up, punta - mano).eulerAngles;
                        break;
                    }
                case "campanear_recreo":
                    {
                        float s = Pose.Onda(t, 0.8f);
                        float alto = Pose.Rampa(Pose.Vaiven(t, 4f), 0f, 0.5f);
                        p.cabezaY = 34f * Pose.Onda(t, 4f); p.cabezaX = -8f; p.girar = 14f * Pose.Onda(t, 4f); p.inclinar = -4f;
                        p.ladear = -5f * alto;
                        p.ManoD(0.25f + 0.035f * s, 0.72f + 0.24f * alto, 0.14f);
                        p.ManoI(-0.07f, 0.74f + 0.05f * alto, 0.17f); p.poloI = new Vector3(-1f, -0.7f, 0f);
                        p.pieI = new Vector3(-0.03f, 0f, 0f); p.pieD = new Vector3(0.03f, 0f, 0f);
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero; p.objetoGiro = new Vector3(0f, 0f, 36f * s);
                        break;
                    }
                case "mostrar_mapa":
                    {
                        float alza = Pose.Vaiven(t, 4f);
                        float giro = 36f * Pose.Onda(t, 4f);
                        var q = Quaternion.Euler(0f, giro, 0f);
                        var pos = new Vector3(0f, 0.48f + 0.13f * alza, 0f) + q * new Vector3(0f, 0f, 0.2f);
                        var rot = new Vector3(-28f + 28f * alza, giro, 7f * Pose.Onda(t, 2f));
                        p.Objeto(pos, rot);
                        p.agarraI = true; p.poloI = new Vector3(-1f, -0.8f, 0f); p.poloD = new Vector3(1f, -0.8f, 0f);
                        // la derecha suelta el borde y toca un pais
                        float w = Pose.Rampa(Pose.Vaiven(t, 2f), 0.25f, 0.75f);
                        var rq = Quaternion.Euler(rot);
                        var borde = pos + rq * c.AgarreD / H;
                        var pais = pos + rq * new Vector3(0.09f + 0.04f * Pose.Onda(t, 0.8f), 0.02f, -0.04f) / H;
                        var m = Vector3.Lerp(borde, pais, w);
                        p.ManoD(m.x, m.y, m.z);
                        p.girar = giro * 0.6f; p.cabezaX = 22f - 24f * alza; p.cabezaY = -giro * 0.5f;
                        p.pieD = new Vector3(0.02f, 0f, 0.06f * alza);
                        break;
                    }
                case "acomodar_estante":
                    {
                        // toma la pila delante, estante de arriba, vuelve, estante de abajo
                        var m = Claves(t, 4f, Curva2);
                        float u = Pose.Ciclo(t, 4f) * 4f;
                        float abajo = Pose.Rampa(u, 2.1f, 3f) * (1f - Pose.Rampa(u, 3.2f, 4f));
                        float arriba = Pose.Rampa(u, 0.1f, 1f) * (1f - Pose.Rampa(u, 1.2f, 2f));
                        p.bajar = 0.3f * abajo; p.inclinar = 6f + 18f * abajo - 8f * arriba; p.cabezaX = 20f * abajo - 20f * arriba + 6f;
                        p.girar = 34f * (arriba + abajo); p.cabezaY = 22f * (arriba + abajo) - 8f * Pose.Onda(t, 2f);
                        p.ManoD(m.x, m.y, m.z); p.poloD = new Vector3(1f, -1f, 0f);
                        p.ManoI(-0.1f, 0.56f - 0.14f * abajo, 0.17f);
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero; p.objetoGiro = new Vector3(0f, p.girar, 0f);
                        break;
                    }
                case "agitar_matraz":
                    {
                        float a = t * Mathf.PI * 2f / 0.8f;
                        float mira = Pose.Rampa(Pose.Vaiven(t, 4f), 0.55f, 0.95f);
                        var m = Vector3.Lerp(new Vector3(0.1f + 0.045f * Mathf.Cos(a), 0.63f, 0.23f + 0.045f * Mathf.Sin(a)), new Vector3(0.13f, 0.95f, 0.22f), mira);
                        p.ManoD(m.x, m.y, m.z);
                        // la izquierda anota en la mesa y sube al menton cuando mira el matraz
                        var i = Vector3.Lerp(new Vector3(-0.14f + 0.025f * Mathf.Sin(a * 1.5f), 0.54f, 0.24f), new Vector3(-0.04f, 0.82f, 0.13f), mira);
                        p.ManoI(i.x, i.y, i.z); p.poloI = new Vector3(-1f, -0.7f, 0f);
                        p.inclinar = 16f - 22f * mira; p.cabezaX = 20f - 42f * mira; p.cabezaY = -14f * (1f - mira) + 16f * mira; p.girar = -8f + 18f * mira;
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero;
                        p.objetoGiro = new Vector3(14f * Mathf.Sin(a) * (1f - mira), 0f, -14f * Mathf.Cos(a) * (1f - mira));
                        break;
                    }
                case "bendecir":
                    {
                        // la cruz: frente, pecho, un hombro, el otro, y vuelve al centro
                        var m = Claves(t, 4f, Curva3);
                        p.ManoD(m.x, m.y, m.z); p.poloD = new Vector3(1f, -0.8f, 0f);
                        p.inclinar = 7f * Pose.Vaiven(t, 4f); p.cabezaX = 9f * Pose.Onda(t, 2f); p.cabezaY = (m.x - 0.08f) * 70f; p.girar = (m.x - 0.08f) * 40f;
                        p.Objeto(new Vector3(-0.09f, 0.62f, 0.15f), new Vector3(-20f, 90f, 0f));
                        p.agarraI = true; p.poloI = new Vector3(-1f, -0.8f, -0.3f);
                        break;
                    }
                case "rezar_rosario":
                    {
                        float cielo = Pose.Rampa(Pose.Vaiven(t, 4f), 0.05f, 0.98f);
                        float cuenta = Pose.Onda(t, 1f);
                        p.bajar = 0.34f - 0.14f * cielo; p.pieI = new Vector3(0f, 0f, 0.07f); p.pieD = new Vector3(0f, 0f, -0.09f);
                        p.inclinar = 20f - 26f * cielo; p.cabezaX = 24f - 52f * cielo; p.ladear = 4f * Pose.Onda(t, 2f);
                        float y = 0.52f + 0.26f * cielo, z = 0.23f + 0.03f * cielo;
                        p.ManoI(-0.022f, y + 0.012f * cuenta, z); p.ManoD(0.022f, y - 0.012f * cuenta, z);
                        p.poloI = new Vector3(-1f, -0.8f, 0f); p.poloD = new Vector3(1f, -0.8f, 0f);
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = new Vector3(-0.015f, 0f, 0f);
                        break;
                    }
                case "dirigir_coro":
                    {
                        // compas de 2 s en ocho; la intensidad crece y baja cada 4 s
                        float a = t * Mathf.PI * 2f / 2f, f = 0.55f + 0.45f * Pose.Vaiven(t, 4f);
                        var d = new Vector3(0.22f + 0.13f * f * Mathf.Sin(a), 0.74f + 0.12f * f * Mathf.Sin(2f * a), 0.25f);
                        p.ManoD(d.x, d.y, d.z);
                        p.ManoI(-0.23f - 0.1f * f * Mathf.Sin(a), 0.6f + 0.28f * Pose.Vaiven(t, 4f), 0.21f);
                        p.poloI = new Vector3(-1f, -0.7f, 0f); p.poloD = new Vector3(1f, -0.7f, 0f);
                        p.girar = 20f * Pose.Onda(t, 4f); p.cabezaY = 14f * Pose.Onda(t, 4f, 0.2f); p.cabezaX = 6f * Pose.Onda(t, 1f);
                        p.inclinar = 3f + 5f * Pose.Onda(t, 2f); p.bajar = 0.03f + 0.03f * Pose.Vaiven(t, 1f);
                        p.pieI = new Vector3(-0.05f, 0f, 0f); p.pieD = new Vector3(0.05f, 0f, 0f);
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero;
                        p.objetoGiro = new Vector3(-35f - 20f * Mathf.Sin(2f * a), 25f * Mathf.Sin(a), 0f);
                        break;
                    }
            }
        }
    }
}
