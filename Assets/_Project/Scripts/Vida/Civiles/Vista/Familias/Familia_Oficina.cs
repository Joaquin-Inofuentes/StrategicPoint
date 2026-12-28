using UnityEngine;

namespace SP.Vida.Gente
{
    // Oficina y funcionarios.
    [FamiliaVida("oficina", "civiles")]
    public sealed class Familia_Oficina : FamiliaCivil
    {
        static readonly Color Metal = new Color(0.62f, 0.65f, 0.7f), Negro = new Color(0.08f, 0.08f, 0.09f), Blanco = new Color(0.93f, 0.93f, 0.9f),
            Rojo = new Color(0.75f, 0.1f, 0.08f), Madera = new Color(0.5f, 0.33f, 0.18f), Oro = new Color(0.86f, 0.68f, 0.18f),
            Carton = new Color(0.78f, 0.62f, 0.36f), Billete = new Color(0.35f, 0.62f, 0.38f), Celeste = new Color(0.4f, 0.7f, 0.92f);

        // Escritorio con patas: tapa a 'alto' (metros), centrado en (x, z).
        static void Mesa(CuerpoCivil c, Color color, float x, float alto, float z, float ancho, float fondo)
        {
            c.Caja(Hueso.Puesto, color, new Vector3(x, alto, z), new Vector3(ancho, 0.045f, fondo));
            for (int i = -1; i <= 1; i += 2) c.Caja(Hueso.Puesto, color * 0.75f, new Vector3(x + i * (ancho * 0.5f - 0.03f), alto * 0.5f, z), new Vector3(0.04f, alto, fondo * 0.85f));
        }

        public override void Vestir(CuerpoCivil c)
        {
            float H = c.H, r = c.HCabeza * 0.5f, t = c.LTorso, w = c.AnchoTorso, d = c.ProfTorso;
            switch (c.Ficha.Objeto)
            {
                case "sello":
                    c.Esfera(Hueso.Objeto, Madera, new Vector3(0f, 0f, 0f), 0.035f, null, 8);
                    c.Cilindro(Hueso.Objeto, Madera, new Vector3(0f, -0.045f, 0f), 0.02f, 0.08f);
                    c.Caja(Hueso.Objeto, Negro, new Vector3(0f, -0.1f, 0f), new Vector3(0.09f, 0.04f, 0.07f));
                    // manguitos de oficinista
                    for (int i = 0; i < 2; i++) c.Cilindro(i == 0 ? Hueso.AnteI : Hueso.AnteD, Negro, new Vector3(0f, -c.LAntebrazo * 0.62f, 0f), 0.028f * H * c.Grosor, c.LAntebrazo * 0.6f);
                    Mesa(c, Madera, 0f, H * 0.48f, 0.46f, 0.85f, 0.36f);
                    c.Caja(Hueso.Puesto, Blanco, new Vector3(0.02f, H * 0.48f + 0.028f, 0.42f), new Vector3(0.22f, 0.008f, 0.26f));
                    c.Caja(Hueso.Puesto, Rojo, new Vector3(0.28f, H * 0.48f + 0.04f, 0.4f), new Vector3(0.12f, 0.035f, 0.1f));
                    // pila de expedientes
                    c.Caja(Hueso.Puesto, Carton, new Vector3(-0.3f, H * 0.48f + 0.07f, 0.5f), new Vector3(0.2f, 0.09f, 0.26f));
                    c.Caja(Hueso.Puesto, Blanco, new Vector3(-0.29f, H * 0.48f + 0.145f, 0.49f), new Vector3(0.19f, 0.06f, 0.24f), new Vector3(0f, 12f, 0f));
                    c.Caja(Hueso.Puesto, Carton * 0.85f, new Vector3(-0.31f, H * 0.48f + 0.205f, 0.5f), new Vector3(0.2f, 0.06f, 0.26f), new Vector3(0f, -9f, 0f));
                    break;
                case "tijera_gigante":
                    // origen entre las dos manijas; las hojas van hacia adelante
                    for (int i = -1; i <= 1; i += 2)
                    {
                        c.Aro(Hueso.Objeto, Rojo, new Vector3(i * 0.09f, 0f, 0f), 0.06f, 0.018f);
                        c.Barra(Hueso.Objeto, Oro, new Vector3(i * 0.06f, 0f, 0.05f), new Vector3(0f, 0f, 0.18f), 0.018f);
                        c.Barra(Hueso.Objeto, Metal, new Vector3(0f, i * 0.012f, 0.18f), new Vector3(-i * 0.09f, i * 0.012f, 0.52f), 0.02f);
                    }
                    c.Esfera(Hueso.Objeto, Oro, new Vector3(0f, 0f, 0.18f), 0.028f, null, 8);
                    c.AgarreI = new Vector3(-0.11f, 0f, 0f); c.AgarreD = new Vector3(0.11f, 0f, 0f);
                    // banda cruzada y medalla
                    c.Barra(Hueso.Columna2, Celeste, new Vector3(-w * 0.42f, t * 0.5f, d * 0.5f), new Vector3(w * 0.4f, -t * 0.22f, d * 0.66f), 0.022f * H);
                    c.Barra(Hueso.Columna2, Blanco, new Vector3(-w * 0.4f, t * 0.5f, d * 0.55f), new Vector3(w * 0.42f, -t * 0.22f, d * 0.71f), 0.008f * H);
                    c.Barra(Hueso.Columna2, Celeste, new Vector3(-w * 0.42f, t * 0.5f, -d * 0.5f), new Vector3(w * 0.4f, -t * 0.22f, -d * 0.6f), 0.022f * H);
                    c.Cilindro(Hueso.Columna2, Oro, new Vector3(w * 0.4f, -t * 0.28f, d * 0.72f), 0.028f * H, 0.012f, new Vector3(90f, 0f, 0f), 10);
                    // cinta roja entre dos postes
                    for (int i = -1; i <= 1; i += 2)
                    {
                        c.Cilindro(Hueso.Puesto, Oro, new Vector3(i * 0.7f, H * 0.28f, 0.8f), 0.03f, H * 0.56f);
                        c.Esfera(Hueso.Puesto, Oro, new Vector3(i * 0.7f, H * 0.57f, 0.8f), 0.05f, null, 8);
                        c.Caja(Hueso.Puesto, Rojo, new Vector3(i * 0.36f, H * 0.53f, 0.8f), new Vector3(0.68f, 0.07f, 0.01f));
                    }
                    break;
                case "lupa":
                    c.Cilindro(Hueso.Objeto, Negro, new Vector3(0f, -0.02f, 0f), 0.022f, 0.12f);
                    c.Aro(Hueso.Objeto, Oro, new Vector3(0f, 0.13f, 0f), 0.085f, 0.018f, new Vector3(90f, 0f, 0f));
                    c.Cilindro(Hueso.Objeto, Celeste, new Vector3(0f, 0.13f, 0f), 0.074f, 0.006f, new Vector3(90f, 0f, 0f), 12);
                    // cajon de mercaderia sospechosa en el piso
                    c.Caja(Hueso.Puesto, Madera, new Vector3(0.05f, 0.11f, 0.58f), new Vector3(0.46f, 0.22f, 0.3f));
                    for (int i = -1; i <= 1; i++) c.Esfera(Hueso.Puesto, i == 0 ? Billete : Rojo, new Vector3(0.05f + i * 0.13f, 0.25f, 0.58f), 0.06f, null, 8);
                    break;
                case "fajo":
                    c.Caja(Hueso.Objeto, Billete, new Vector3(0f, 0f, 0.02f), new Vector3(0.09f, 0.045f, 0.17f));
                    c.Caja(Hueso.Objeto, Blanco, new Vector3(0f, 0f, 0.02f), new Vector3(0.095f, 0.05f, 0.04f));
                    // visera verde
                    c.Aro(Hueso.Cabeza, Billete, new Vector3(0f, r * 1.48f, 0f), r * 0.98f, r * 0.14f);
                    c.Caja(Hueso.Cabeza, Billete, new Vector3(0f, r * 1.46f, r * 1.3f), new Vector3(r * 1.6f, r * 0.08f, r * 0.85f), new Vector3(12f, 0f, 0f), r * 0.03f);
                    // mostrador de caja: tapa baja y reja solo a los costados, para que se vean la cara y los billetes
                    c.Caja(Hueso.Puesto, Madera, new Vector3(0f, H * 0.215f, 0.48f), new Vector3(0.9f, H * 0.43f, 0.22f));
                    c.Caja(Hueso.Puesto, Madera * 0.7f, new Vector3(0f, H * 0.44f, 0.46f), new Vector3(1.0f, 0.04f, 0.32f));
                    for (int i = -1; i <= 1; i += 2)
                    {
                        for (int j = 0; j < 2; j++) c.Cilindro(Hueso.Puesto, Oro, new Vector3(i * (0.34f + j * 0.14f), H * 0.66f, 0.56f), 0.014f, H * 0.42f);
                        c.Caja(Hueso.Puesto, Oro, new Vector3(i * 0.41f, H * 0.87f, 0.56f), new Vector3(0.2f, 0.045f, 0.045f));
                    }
                    for (int i = 0; i < 3; i++) c.Cilindro(Hueso.Puesto, Oro, new Vector3(-0.28f + i * 0.08f, H * 0.46f + 0.03f + i * 0.012f, 0.4f), 0.03f, 0.04f + i * 0.025f);
                    break;
                case "libro_protocolo":
                    c.Caja(Hueso.Objeto, new Color(0.45f, 0.08f, 0.1f), Vector3.zero, new Vector3(0.07f, 0.34f, 0.27f), default, 0.012f);
                    c.Caja(Hueso.Objeto, Blanco, new Vector3(0.037f, 0f, 0f), new Vector3(0.008f, 0.31f, 0.24f));
                    c.Caja(Hueso.Objeto, Oro, new Vector3(0f, 0.12f, 0f), new Vector3(0.078f, 0.025f, 0.275f));
                    // pluma en la mano
                    c.Barra(Hueso.ManoD, Blanco, new Vector3(0f, -c.LMano * 0.8f, 0.02f), new Vector3(0.05f, c.LMano * 0.7f, -0.02f), 0.008f);
                    c.Caja(Hueso.ManoD, Blanco, new Vector3(0.06f, c.LMano * 0.95f, -0.025f), new Vector3(0.012f, 0.11f, 0.045f), new Vector3(0f, 0f, -20f), 0.004f);
                    // atril y tintero
                    c.Cilindro(Hueso.Puesto, Madera, new Vector3(0f, H * 0.24f, 0.46f), 0.045f, H * 0.48f);
                    c.Caja(Hueso.Puesto, Madera, new Vector3(0f, 0.02f, 0.46f), new Vector3(0.36f, 0.04f, 0.3f));
                    c.Caja(Hueso.Puesto, Madera, new Vector3(0f, H * 0.49f, 0.43f), new Vector3(0.5f, 0.035f, 0.32f), new Vector3(-18f, 0f, 0f));
                    c.Caja(Hueso.Puesto, Madera, new Vector3(0.34f, H * 0.49f, 0.42f), new Vector3(0.18f, 0.03f, 0.16f));
                    c.Cilindro(Hueso.Puesto, Negro, new Vector3(0.34f, H * 0.49f + 0.045f, 0.42f), 0.038f, 0.07f);
                    break;
                case "tubo_telefono":
                    c.Cilindro(Hueso.Objeto, Negro, new Vector3(0f, 0f, 0f), 0.02f, 0.17f);
                    c.Esfera(Hueso.Objeto, Negro, new Vector3(0f, 0.09f, 0.015f), 0.038f, null, 8);
                    c.Esfera(Hueso.Objeto, Negro, new Vector3(0f, -0.09f, 0.015f), 0.038f, null, 8);
                    Mesa(c, new Color(0.55f, 0.57f, 0.6f), -0.06f, H * 0.47f, 0.47f, 0.8f, 0.34f);
                    // maquina de escribir con hoja
                    c.Caja(Hueso.Puesto, new Color(0.2f, 0.35f, 0.3f), new Vector3(-0.13f, H * 0.47f + 0.06f, 0.45f), new Vector3(0.3f, 0.08f, 0.2f), default, 0.02f);
                    c.Cilindro(Hueso.Puesto, Negro, new Vector3(-0.13f, H * 0.47f + 0.12f, 0.53f), 0.028f, 0.34f, new Vector3(0f, 0f, 90f));
                    c.Caja(Hueso.Puesto, Blanco, new Vector3(-0.13f, H * 0.47f + 0.22f, 0.54f), new Vector3(0.2f, 0.18f, 0.006f));
                    c.Caja(Hueso.Puesto, Negro, new Vector3(0.22f, H * 0.47f + 0.05f, 0.47f), new Vector3(0.14f, 0.06f, 0.14f), default, 0.02f);
                    break;
                case "planilla":
                    c.Caja(Hueso.Objeto, Madera, Vector3.zero, new Vector3(0.022f, 0.31f, 0.23f), default, 0.006f);
                    c.Caja(Hueso.Objeto, Blanco, new Vector3(0.014f, -0.01f, 0f), new Vector3(0.008f, 0.27f, 0.2f));
                    c.Caja(Hueso.Objeto, Metal, new Vector3(0.018f, 0.14f, 0f), new Vector3(0.015f, 0.035f, 0.09f));
                    for (int i = 0; i < 4; i++) c.Caja(Hueso.Objeto, Negro, new Vector3(0.019f, 0.07f - i * 0.055f, 0f), new Vector3(0.003f, 0.012f, 0.15f));
                    c.AgarreI = new Vector3(-0.02f, 0.11f, -0.02f);
                    // lapicera
                    c.Cilindro(Hueso.ManoD, Celeste, new Vector3(0f, -c.LMano * 0.7f, 0.035f), 0.009f, 0.14f, new Vector3(55f, 0f, 0f));
                    break;
                case "carrito_expedientes":
                    {
                        // origen = manija, a la altura de las manos
                        float piso = -(c.LPierna + 0.02f * H), bajo = piso + 0.2f, alto = -0.16f;
                        c.Barra(Hueso.Objeto, Metal, new Vector3(-0.24f, 0f, -0.06f), new Vector3(0.24f, 0f, -0.06f), 0.018f);
                        for (int i = -1; i <= 1; i += 2)
                        {
                            c.Barra(Hueso.Objeto, Metal, new Vector3(i * 0.22f, 0f, -0.06f), new Vector3(i * 0.22f, alto, 0.13f), 0.016f);
                            for (int j = 0; j < 2; j++)
                            {
                                float z = 0.14f + j * 0.42f;
                                c.Barra(Hueso.Objeto, Metal, new Vector3(i * 0.22f, alto, z), new Vector3(i * 0.22f, piso + 0.07f, z), 0.016f);
                                c.Cilindro(Hueso.Objeto, Negro, new Vector3(i * 0.22f, piso + 0.06f, z), 0.06f, 0.035f, new Vector3(0f, 0f, 90f));
                            }
                        }
                        c.Caja(Hueso.Objeto, Madera, new Vector3(0f, alto, 0.35f), new Vector3(0.48f, 0.035f, 0.46f));
                        c.Caja(Hueso.Objeto, Madera, new Vector3(0f, bajo, 0.35f), new Vector3(0.48f, 0.035f, 0.46f));
                        for (int i = 0; i < 5; i++)
                        {
                            var col = i % 2 == 0 ? Carton : Blanco;
                            c.Caja(Hueso.Objeto, col, new Vector3(-0.17f + i * 0.085f, alto + 0.12f + (i % 3) * 0.015f, 0.36f), new Vector3(0.06f, 0.2f + (i % 3) * 0.03f, 0.3f));
                        }
                        c.Caja(Hueso.Objeto, Carton * 0.8f, new Vector3(0f, bajo + 0.09f, 0.35f), new Vector3(0.36f, 0.14f, 0.32f));
                        c.AgarreI = new Vector3(-0.19f, 0f, -0.06f); c.AgarreD = new Vector3(0.19f, 0f, -0.06f);
                        // sobre en la mano y escritorio de destino a la derecha
                        c.Caja(Hueso.ManoD, Carton, new Vector3(0f, -c.LMano * 0.9f, 0.05f), new Vector3(0.025f, 0.17f, 0.22f));
                        Mesa(c, Madera * 0.9f, 0.68f, H * 0.45f, 0.05f, 0.34f, 0.55f);
                        c.Caja(Hueso.Puesto, Carton, new Vector3(0.7f, H * 0.45f + 0.05f, -0.1f), new Vector3(0.22f, 0.06f, 0.18f));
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
                case "sellar_formularios":
                    {
                        // tampon (derecha) - hoja (centro), con golpe seco sobre la hoja
                        float a = Pose.Ciclo(t, 2f);
                        float x = Mathf.Lerp(0.17f, 0.02f, Pose.Rampa(a, 0.1f, 0.45f) - Pose.Rampa(a, 0.65f, 1f));
                        float y = 0.575f + 0.14f * Pose.Rampa(a, 0.15f, 0.42f) - 0.14f * Pose.Rampa(a, 0.45f, 0.65f) + 0.05f * Mathf.Sin(Pose.Rampa(a, 0.65f, 1f) * Mathf.PI);
                        float golpe = Pose.Rampa(a, 0.42f, 0.62f) - Pose.Rampa(a, 0.7f, 0.95f);
                        p.inclinar = 10f + 10f * golpe; p.girar = 14f - 14f * Pose.Rampa(a, 0.1f, 0.45f) + 14f * Pose.Rampa(a, 0.65f, 1f) - 14f;
                        p.cabezaX = 14f + 8f * golpe;
                        float hoja = Pose.Rampa(t % 4f, 3f, 3.4f) - Pose.Rampa(t % 4f, 3.4f, 3.9f);
                        p.ManoI(-0.1f - 0.09f * hoja, 0.55f + 0.08f * hoja, 0.22f);
                        p.ManoD(x, y, 0.24f);
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero;
                        break;
                    }
                case "cortar_cinta":
                    {
                        float a = t % 4f;
                        float alza = Pose.Rampa(a, 1.6f, 2.7f) - Pose.Rampa(a, 2.95f, 4f);
                        float corte = (1f - alza) * Pose.Onda(t, 0.8f) * (Pose.Rampa(a, 0.3f, 0.7f) - Pose.Rampa(a, 1.4f, 1.7f));
                        var pos = Vector3.Lerp(new Vector3(0f, 0.53f, 0.2f), new Vector3(0f, 0.86f, 0.3f), alza);
                        pos.z += 0.025f * corte;
                        p.Objeto(pos, new Vector3(Mathf.Lerp(4f, -55f, alza), 4f * corte, 0f));
                        p.agarraI = p.agarraD = true; p.poloI = new Vector3(-1f, -0.5f, -0.2f); p.poloD = new Vector3(1f, -0.5f, -0.2f);
                        p.inclinar = 14f * (1f - alza) - 6f * alza; p.cabezaX = 14f * (1f - alza) - 8f * alza;
                        p.cabezaY = 30f * alza * Pose.Onda(t, 1.333f);
                        p.pieD.z = 0.07f * (1f - alza);
                        break;
                    }
                case "inspeccionar_lupa":
                    {
                        float a = t % 4f;
                        float k = Pose.Rampa(a, 0.3f, 1.2f) - Pose.Rampa(a, 2.3f, 3.2f);   // 1 = agachada
                        float barrido = Pose.Onda(t, 1f) * k;
                        p.bajar = 0.42f * k; p.pieI.z = 0.1f; p.pieD.z = -0.08f;
                        p.inclinar = 4f + 30f * k; p.cabezaX = -2f + 24f * k;
                        p.girar = 8f * barrido; p.cabezaY = 24f * (1f - k) * Pose.Onda(t, 2f);
                        float ojos = (c.AltoHombro + c.LCuello) / H;
                        var arriba = new Vector3(0.09f, ojos - 0.06f, 0.2f);
                        var abajo = new Vector3(0.03f + 0.09f * barrido, 0.29f, 0.31f);
                        var m = Vector3.Lerp(arriba, abajo, k);
                        p.ManoD(m.x, m.y, m.z); p.ManoI(-0.08f, 0.5f - 0.2f * k, -0.1f + 0.22f * k);
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero;
                        break;
                    }
                case "contar_billetes":
                    {
                        float pasa = Pose.Vaiven(t, 0.5f);
                        float a = t % 4f, mira = Pose.Rampa(a, 2.6f, 3f) - Pose.Rampa(a, 3.5f, 3.95f);
                        p.inclinar = 9f - 9f * mira; p.cabezaX = 24f - 30f * mira; p.cabezaY = -28f * mira;
                        p.ladear = 4f * Pose.Onda(t, 2f);
                        p.ManoI(-0.035f, 0.63f, 0.2f);
                        p.ManoD(0.05f + 0.085f * pasa * (1f - mira), 0.64f + 0.03f * pasa, 0.2f);
                        p.objeto = true; p.objetoEnManoI = true; p.objetoPos = new Vector3(0.012f, 0f, 0f); p.objetoGiro = new Vector3(0f, 70f, 0f);
                        break;
                    }
                case "firmar_acta":
                    {
                        float a = t % 4f;
                        float tinta = Pose.Rampa(a, 0f, 0.6f) - Pose.Rampa(a, 0.9f, 1.5f);   // va al tintero
                        float firma = Pose.Rampa(a, 1.5f, 1.8f) - Pose.Rampa(a, 2.7f, 3f);
                        float floreo = Pose.Rampa(a, 2.7f, 3.35f) - Pose.Rampa(a, 3.35f, 4f);
                        var q = new Vector3(0.04f + 0.035f * Pose.Onda(t, 0.5f) * firma, 0.56f + 0.012f * Pose.Onda(t, 1f) * firma, 0.24f);
                        q = Vector3.Lerp(q, new Vector3(0.21f, 0.59f, 0.24f), tinta);
                        q = Vector3.Lerp(q, new Vector3(0.19f, 0.69f, 0.26f), floreo);
                        p.inclinar = 12f - 8f * floreo; p.cabezaX = 20f - 14f * floreo; p.cabezaY = 18f * tinta; p.girar = 9f * tinta;
                        p.ManoI(-0.13f, 0.55f, 0.22f); p.ManoD(q.x, q.y, q.z);
                        p.Objeto(new Vector3(-0.005f, (H * 0.49f + 0.055f) / H, 0.42f / H), new Vector3(-18f, 0f, 90f));
                        break;
                    }
                case "atender_telefono":
                    {
                        float a = t % 4f;
                        float oreja = (c.AltoHombro + c.LCuello + c.HCabeza * 0.45f) / H;
                        float x = c.HCabeza * 0.5f / H + 0.022f;
                        float tapa = Pose.Rampa(a, 2f, 2.9f) - Pose.Rampa(a, 3.1f, 4f);   // aparta el tubo para avisar
                        var m = Vector3.Lerp(new Vector3(x, oreja - 0.01f, 0.03f), new Vector3(0.13f, 0.66f, 0.17f), tapa);
                        p.ManoD(m.x, m.y, m.z); p.poloD = new Vector3(1f, -0.8f, 0f);
                        float tecla = (1f - tapa) * Pose.Onda(t, 0.5f);
                        p.ManoI(-0.08f + 0.035f * Pose.Onda(t, 2f), 0.55f + 0.025f * tecla, 0.24f);
                        p.ladear = 8f * (1f - tapa); p.cabezaY = -16f + 46f * tapa; p.cabezaX = 8f + 7f * Pose.Onda(t, 1.333f) * (1f - tapa);
                        p.girar = -8f + 18f * tapa; p.inclinar = 7f;
                        p.objeto = true; p.objetoEnManoD = true; p.objetoPos = Vector3.zero;
                        break;
                    }
                case "encuestar":
                    {
                        p.puesto = false;
                        float a = t % 4f;
                        float pregunta = Pose.Rampa(a, 1.6f, 2.2f) - Pose.Rampa(a, 3.3f, 3.95f);
                        var anota = new Vector3(0.02f + 0.03f * Pose.Onda(t, 0.8f), 0.66f + 0.018f * Pose.Onda(t, 0.4f * 2f, 0.25f), 0.2f);
                        var senala = new Vector3(0.16f + 0.05f * Pose.Onda(t, 1f), 0.7f, 0.37f);
                        var m = Vector3.Lerp(anota, senala, pregunta);
                        p.ManoD(m.x, m.y, m.z);
                        p.Objeto(new Vector3(-0.04f, 0.64f, 0.19f), new Vector3(-40f, 0f, 90f));
                        p.agarraI = true; p.poloI = new Vector3(-1f, -0.7f, -0.3f);
                        p.cabezaX = 22f - 24f * pregunta + 9f * pregunta * Pose.Onda(t, 0.8f);
                        p.inclinar = 3f + 7f * pregunta; p.caderaZ = 0.04f * pregunta; p.caderaX = 0.03f * Pose.Onda(t, 4f);
                        p.pieD.z = 0.12f * pregunta; p.pieD.y = 0.04f * Mathf.Sin(Mathf.PI * pregunta);
                        break;
                    }
                case "repartir_expedientes":
                    {
                        float a = t % 4f;
                        float entrega = Pose.Rampa(a, 1.2f, 2f) - Pose.Rampa(a, 2.8f, 3.6f);
                        float saca = Pose.Rampa(a, 0f, 0.5f) - Pose.Rampa(a, 0.7f, 1.3f);
                        var toma = new Vector3(0.08f, c.LPierna / H + 0.06f, 0.36f);
                        var q = Vector3.Lerp(new Vector3(0.13f, c.LPierna / H + 0.06f, 0.24f), toma, saca);
                        q = Vector3.Lerp(q, new Vector3(0.36f, 0.56f, 0.06f), entrega);
                        q.y += 0.1f * Mathf.Sin(Mathf.PI * entrega);
                        p.ManoD(q.x, q.y, q.z); p.poloD = new Vector3(1f, -0.3f, -0.6f);
                        p.Objeto(new Vector3(0f, c.LPierna / H + 0.02f, 0.27f), Vector3.zero);
                        p.agarraI = true;
                        p.girar = 38f * entrega; p.caderaGiro = 14f * entrega; p.cabezaY = 30f * entrega;
                        p.inclinar = 8f + 14f * saca + 8f * entrega; p.cabezaX = 6f + 12f * saca;
                        p.bajar = 0.04f + 0.08f * saca; p.caderaX = 0.04f * entrega;
                        break;
                    }
            }
        }
    }
}
