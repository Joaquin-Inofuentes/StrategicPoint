using UnityEngine;
using SP.Vida;

namespace SP.Vida.Tropa
{
    // Irregulares: equipo improvisado y gestos de gente sin instruccion (o con la propia).
    [FamiliaVida("irregulares", "soldados")]
    public sealed class FamiliaIrregulares : FamiliaDeVista
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public override void Equipar(FichaDeSoldado f, Equipo e)
        {
            e.OcultaArmaDelJuego = true;
            switch (f.Id)
            {
                case "irregulares-01":   // chapa de cartel octogonal al pecho, panuelo plano y horca de tres dientes sobre la cabeza
                    e.Cilindro(Hueso.Pecho, 0.17f, 0.025f, V(0f, -0.02f, 0.13f), Tinta.Rojo, V(90f, 0f, 0f), 8);
                    e.Cilindro(Hueso.Pecho, 0.12f, 0.03f, V(0f, -0.02f, 0.135f), Tinta.Blanco, V(90f, 0f, 0f), 8);
                    e.Cilindro(Hueso.Cabeza, 0.12f, 0.035f, V(0f, 0.1f, -0.01f), Tinta.Marron, default, 4);
                    e.Caja(Hueso.Cabeza, 0.05f, 0.06f, 0.09f, V(0f, 0.08f, -0.12f), Tinta.Marron);
                    // horca: mango desde la cadera hasta por encima de la cabeza
                    e.Barra(Hueso.ManoI, V(0f, -0.42f, 0f), V(0f, 0.55f, 0f), 0.014f, Tinta.Madera);
                    e.Barra(Hueso.ManoI, V(-0.15f, 0.55f, 0f), V(0.15f, 0.55f, 0f), 0.014f, Tinta.Metal);
                    for (int s = -1; s <= 1; s++) e.Barra(Hueso.ManoI, V(s * 0.15f, 0.55f, 0f), V(s * 0.15f, 0.74f, 0f), 0.012f, Tinta.Metal);
                    // escopeta quebrada en la derecha
                    e.Caja(Hueso.ManoD, 0.04f, 0.07f, 0.16f, V(0f, 0f, 0f), Tinta.Madera);
                    e.Cilindro(Hueso.ManoD, 0.018f, 0.28f, V(0.012f, -0.08f, 0.17f), Tinta.GrisOscuro, V(125f, 0f, 0f));
                    e.Cilindro(Hueso.ManoD, 0.018f, 0.28f, V(-0.022f, -0.08f, 0.17f), Tinta.GrisOscuro, V(125f, 0f, 0f));
                    e.Cilindro(Hueso.Cadera, 0.11f, 0.05f, V(0f, 0.02f, 0f), Tinta.Cuero);
                    break;

                case "irregulares-02":   // poncho en rombo ancho y bajo, panuelo con colas largas y fusil asomando
                    e.Cono(Hueso.Pecho, 0.39f, 0.07f, 0.13f, V(0f, 0.005f, 0f), Tinta.Marron, default, 4);
                    e.Cono(Hueso.Pecho, 0.24f, 0.075f, 0.05f, V(0f, 0.09f, 0f), Tinta.Naranja, default, 4);
                    e.Barra(Hueso.Pecho, V(-0.39f, -0.06f, 0f), V(-0.41f, -0.16f, 0f), 0.012f, Tinta.Cuero);
                    e.Barra(Hueso.Pecho, V(0.39f, -0.06f, 0f), V(0.41f, -0.16f, 0f), 0.012f, Tinta.Cuero);
                    e.Cilindro(Hueso.Cabeza, 0.095f, 0.045f, V(0f, 0.085f, 0f), Tinta.Rojo);
                    e.Barra(Hueso.Cabeza, V(0.03f, 0.08f, -0.09f), V(0.09f, -0.2f, -0.22f), 0.02f, Tinta.Rojo);
                    e.Barra(Hueso.Cabeza, V(-0.03f, 0.08f, -0.09f), V(-0.07f, -0.16f, -0.26f), 0.02f, Tinta.Rojo);
                    e.Caja(Hueso.ManoD, 0.035f, 0.07f, 0.2f, V(0f, 0f, 0.02f), Tinta.Madera);
                    e.Cilindro(Hueso.ManoD, 0.016f, 0.4f, V(0f, 0.02f, 0.3f), Tinta.Metal, V(90f, 0f, 0f));
                    e.Cilindro(Hueso.Cadera, 0.07f, 0.05f, V(-0.16f, -0.04f, 0f), Tinta.Metal, V(0f, 0f, 90f));
                    e.Prop(1);   // cable tensado entre las manos
                    e.Barra(Hueso.Piso, V(-0.45f, 0.04f, 0.25f), V(0.45f, 0.04f, 0.25f), 0.008f, Tinta.Metal);
                    e.SinProp();
                    break;

                case "irregulares-03":   // dos fusiles largos en X a la espalda, maletin y bandoleras
                    for (int s = -1; s <= 1; s += 2)
                    {
                        e.Barra(Hueso.Pecho, V(-s * 0.24f, -0.25f, -0.14f - s * 0.015f), V(s * 0.3f, 0.42f, -0.14f - s * 0.015f), 0.02f, Tinta.GrisOscuro);
                        e.Caja(Hueso.Pecho, 0.06f, 0.14f, 0.04f, V(-s * 0.2f, -0.2f, -0.14f - s * 0.015f), Tinta.Madera, V(0f, 0f, -s * 39f));
                        e.Cilindro(Hueso.Pecho, 0.03f, 0.07f, V(s * 0.3f, 0.42f, -0.14f - s * 0.015f), Tinta.Negro, V(0f, 0f, -s * 39f));
                        e.Caja(Hueso.Pecho, 0.05f, 0.34f, 0.03f, V(0f, -0.02f, 0.11f), Tinta.Cuero, V(0f, 0f, s * 36f));
                    }
                    e.Caja(Hueso.ManoI, 0.07f, 0.17f, 0.25f, V(-0.02f, -0.12f, 0f), Tinta.Gris, default, 0.02f);
                    e.Caja(Hueso.ManoI, 0.02f, 0.03f, 0.08f, V(-0.02f, -0.02f, 0f), Tinta.Negro);
                    e.Caja(Hueso.ManoD, 0.035f, 0.06f, 0.14f, V(0f, 0.015f, 0.06f), Tinta.Negro);
                    e.Cilindro(Hueso.Cabeza, 0.13f, 0.012f, V(0f, 0.095f, 0f), Tinta.Negro, default, 10);
                    e.Cilindro(Hueso.Cabeza, 0.075f, 0.075f, V(0f, 0.13f, 0f), Tinta.Negro);
                    e.Prop(1);   // los dos fusiles en las manos
                    e.Cilindro(Hueso.ManoD, 0.02f, 0.5f, V(0f, 0.02f, 0.26f), Tinta.GrisOscuro, V(90f, 0f, 0f));
                    e.Cilindro(Hueso.ManoI, 0.02f, 0.5f, V(0f, 0.02f, 0.26f), Tinta.GrisOscuro, V(90f, 0f, 0f));
                    e.SinProp();
                    e.Prop(2);   // fajo de billetes
                    e.Caja(Hueso.ManoD, 0.055f, 0.015f, 0.11f, V(-0.02f, 0.03f, 0.02f), Tinta.Verde);
                    e.SinProp();
                    break;

                case "irregulares-04":   // tonel de muslos a hombros con la tapa de sombrero
                    e.Torno(Hueso.Columna, 12, V(0f, 0f, 0f), Tinta.Madera, Vector3.zero,
                        new Vector2(0.165f, -0.29f), new Vector2(0.205f, -0.12f), new Vector2(0.21f, 0.02f), new Vector2(0.2f, 0.12f), new Vector2(0.165f, 0.24f));
                    e.Cilindro(Hueso.Columna, 0.197f, 0.025f, V(0f, -0.17f, 0f), Tinta.GrisOscuro, default, 12);
                    e.Cilindro(Hueso.Columna, 0.202f, 0.025f, V(0f, 0.13f, 0f), Tinta.GrisOscuro, default, 12);
                    e.Cilindro(Hueso.Cabeza, 0.155f, 0.03f, V(0f, 0.11f, 0f), Tinta.Madera, default, 12);
                    e.Cilindro(Hueso.Cabeza, 0.04f, 0.04f, V(0f, 0.14f, 0f), Tinta.GrisOscuro);
                    e.Prop(1);   // tenaza
                    e.Barra(Hueso.ManoD, V(0f, 0f, 0f), V(0.04f, 0.01f, 0.2f), 0.011f, Tinta.Metal);
                    e.Barra(Hueso.ManoD, V(0f, 0f, 0f), V(-0.04f, 0.01f, 0.2f), 0.011f, Tinta.Metal);
                    e.Barra(Hueso.ManoD, V(0.04f, 0.01f, 0.2f), V(0.005f, 0.01f, 0.27f), 0.011f, Tinta.Rojo);
                    e.Barra(Hueso.ManoD, V(-0.04f, 0.01f, 0.2f), V(-0.005f, 0.01f, 0.27f), 0.011f, Tinta.Rojo);
                    e.SinProp();
                    break;

                case "irregulares-05":   // capote acampanado hasta los tobillos, capucha alta, farol en palo y campana
                    e.Cono(Hueso.Cadera, 0.25f, 0.11f, 0.45f, V(0f, -0.21f, 0f), Tinta.Azul, default, 10);
                    e.Cilindro(Hueso.Cadera, 0.252f, 0.025f, V(0f, -0.43f, 0f), Tinta.Amarillo, default, 10);
                    e.Cono(Hueso.Pecho, 0.17f, 0.085f, 0.16f, V(0f, 0.02f, 0f), Tinta.Azul, default, 10);
                    e.Cono(Hueso.Cabeza, 0.115f, 0.01f, 0.25f, V(0f, 0.19f, -0.035f), Tinta.Azul, V(-12f, 0f, 0f), 8);
                    e.Barra(Hueso.ManoI, V(0f, -0.3f, 0f), V(0f, 0.72f, 0.06f), 0.012f, Tinta.Madera);
                    e.Barra(Hueso.ManoI, V(0f, 0.72f, 0.06f), V(-0.14f, 0.72f, 0.06f), 0.01f, Tinta.Madera);
                    e.Caja(Hueso.ManoI, 0.09f, 0.12f, 0.09f, V(-0.14f, 0.63f, 0.06f), Tinta.Amarillo, default, 0.015f, true);
                    e.Cono(Hueso.ManoI, 0.07f, 0.01f, 0.05f, V(-0.14f, 0.715f, 0.06f), Tinta.Negro);
                    e.Barra(Hueso.Cadera, V(0.24f, 0.08f, 0.02f), V(0.27f, -0.05f, 0.02f), 0.007f, Tinta.Cuero);
                    e.Cono(Hueso.Cadera, 0.08f, 0.03f, 0.11f, V(0.27f, -0.1f, 0.02f), Tinta.Laton);
                    e.Barra(Hueso.Pecho, V(0.12f, 0.2f, -0.13f), V(0.06f, -0.3f, -0.17f), 0.018f, Tinta.Madera);
                    e.Cilindro(Hueso.Pecho, 0.011f, 0.24f, V(0.135f, 0.32f, -0.12f), Tinta.Metal, V(0f, 0f, -10f));
                    break;

                case "irregulares-06":   // casco olla hasta los ojos, petate vertical en un hombro y jarro
                    e.Torno(Hueso.Cabeza, 10, V(0f, 0.07f, 0f), Tinta.Verde, Vector3.zero,
                        new Vector2(0.19f, -0.02f), new Vector2(0.17f, 0.01f), new Vector2(0.16f, 0.09f), new Vector2(0.11f, 0.15f), new Vector2(0f, 0.17f));
                    e.Cilindro(Hueso.Pecho, 0.095f, 0.77f, V(0.2f, 0.01f, -0.13f), Tinta.Lona, V(0f, 0f, -7f), 10);
                    e.Cilindro(Hueso.Pecho, 0.103f, 0.03f, V(0.235f, 0.29f, -0.13f), Tinta.Cuero, V(0f, 0f, -7f), 10);
                    e.Barra(Hueso.Pecho, V(0.16f, 0.14f, 0f), V(0.05f, -0.1f, 0.12f), 0.012f, Tinta.Cuero);
                    e.Cilindro(Hueso.Cadera, 0.045f, 0.075f, V(-0.19f, -0.07f, 0.02f), Tinta.Blanco);
                    e.Barra(Hueso.Cadera, V(-0.19f, -0.03f, 0.02f), V(-0.15f, 0.05f, 0.02f), 0.006f, Tinta.Cuero);
                    e.Caja(Hueso.ManoD, 0.035f, 0.07f, 0.18f, V(0f, 0f, 0f), Tinta.Madera);
                    e.Cilindro(Hueso.ManoD, 0.016f, 0.3f, V(0f, 0.02f, 0.23f), Tinta.GrisOscuro, V(90f, 0f, 0f));
                    e.Prop(1);   // cargador caido
                    e.Caja(Hueso.Piso, 0.04f, 0.035f, 0.09f, V(-0.08f, 0.025f, 0.24f), Tinta.Negro);
                    e.SinProp();
                    break;
            }
        }

        public override void Porte(FichaDeSoldado f, float t, float metros, ref PoseSoldado p)
        {
            switch (f.Id)
            {
                case "irregulares-01": p.manoI.Poner(-0.2f, -0.08f, 0.12f); p.manoD.Poner(0.13f, -0.2f, 0.12f); p.torsoX += 5f; break;
                case "irregulares-02": p.manoD.Poner(0.08f, -0.18f, 0.13f); p.manoI.Poner(-0.06f, -0.17f, 0.16f); break;
                case "irregulares-03": p.manoI.Poner(-0.19f, -0.24f, 0.02f); p.manoD.Poner(0.16f, -0.16f, 0.14f); break;
                case "irregulares-04": p.manoI.Poner(-0.07f, -0.14f, 0.07f); p.manoD.Poner(0.07f, -0.14f, 0.07f); break;
                case "irregulares-05": p.manoI.Poner(-0.21f, -0.08f, 0.12f); p.manoD.Poner(0.16f, -0.26f, 0.04f); break;
                case "irregulares-06": p.manoD.Poner(0.04f, -0.08f, 0.13f); p.manoI.Poner(-0.04f, -0.02f, 0.14f); p.torsoZ += -6f; p.cabezaX += 6f; break;
            }
        }

        public override float DuracionPropio(FichaDeSoldado f)
        {
            switch (f.Id)
            {
                case "irregulares-01": return 2.0f; case "irregulares-02": return 2.8f; case "irregulares-03": return 2.4f;
                case "irregulares-04": return 3.6f; case "irregulares-05": return 4.0f; default: return 3.0f;
            }
        }

        // Sube en [a,b], se queda y baja en [c,d].
        static float Pulso(float u, float a, float b, float c, float d) => PoseSoldado.Tramo(u, a, b) - PoseSoldado.Tramo(u, c, d);
        static Vector3 L(Vector3 a, Vector3 b, float k) => Vector3.Lerp(a, b, k);

        public override void Propio(FichaDeSoldado f, float t, ref PoseSoldado p)
        {
            float u = Mathf.Repeat(t / DuracionPropio(f), 1f);
            switch (f.Id)
            {
                case "irregulares-01":   // dos golpes de mango, mira a los dos lados, llama con el brazo por detras y adelanta un paso
                {
                    float golpes = Pulso(u, 0f, 0.04f, 0.3f, 0.34f), g = golpes * PoseSoldado.Onda01(u / 0.34f, 2f);
                    p.manoI.Poner(-0.2f, -0.08f + 0.17f * g, 0.14f);
                    p.cabezaY = -65f * Pulso(u, 0.3f, 0.38f, 0.42f, 0.5f) + 65f * Pulso(u, 0.44f, 0.52f, 0.56f, 0.64f);
                    float llama = Pulso(u, 0.56f, 0.64f, 0.84f, 0.92f), vaiven = llama * PoseSoldado.Onda(u - 0.56f, 7f);
                    var m = L(V(0.13f, -0.2f, 0.12f), V(0.2f, 0.22f + 0.1f * vaiven, -0.1f - 0.08f * vaiven), llama);
                    p.manoD.Poner(m.x, m.y, m.z);
                    float paso = Pulso(u, 0.66f, 0.78f, 0.9f, 1f);
                    p.pieI.Poner(-0.1f, 0.05f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(paso)), 0.2f * paso);
                    p.pieD.Poner(0.09f, 0f, -0.02f);
                    p.avance = 0.07f * paso; p.caida = 0.05f * paso; p.torsoX += 5f + 22f * paso + 6f * g;
                    break;
                }
                case "irregulares-02":   // en cuclillas abre los brazos, ata a la izquierda, se corre a la derecha y se tapa: bulto
                {
                    float abajo = Pulso(u, 0f, 0.12f, 0.9f, 1f);
                    float abre = Pulso(u, 0.08f, 0.24f, 0.34f, 0.42f), ata = Pulso(u, 0.34f, 0.42f, 0.5f, 0.58f);
                    float corre = Pulso(u, 0.52f, 0.66f, 0.9f, 1f), tapa = Pulso(u, 0.66f, 0.76f, 0.88f, 0.98f);
                    p.caida = 0.2f * abajo + 0.07f * tapa;
                    p.lado = -0.07f * ata + 0.16f * corre;
                    p.pieD.Poner(0.1f + 0.14f * corre, 0.06f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(corre)), -0.1f);
                    p.pieI.Poner(-0.1f + 0.1f * corre, 0f, 0.1f);
                    var d = V(0.08f, -0.18f, 0.13f); var i = V(-0.06f, -0.17f, 0.16f);
                    d = L(d, V(0.38f, -0.1f, 0.12f), abre); i = L(i, V(-0.38f, -0.1f, 0.12f), abre);
                    float nudo = ata * PoseSoldado.Onda(u, 14f);
                    d = L(d, V(-0.16f + 0.05f * nudo, -0.2f, 0.2f), ata); i = L(i, V(-0.24f, -0.2f - 0.04f * nudo, 0.2f), ata);
                    d = L(d, V(0.08f, 0.17f, 0.11f), tapa); i = L(i, V(-0.08f, 0.17f, 0.11f), tapa);
                    p.manoD.Poner(d.x, d.y, d.z); p.manoI.Poner(i.x, i.y, i.z);
                    p.torsoX += 14f * abajo + 34f * tapa; p.torsoY = -35f * ata; p.cabezaX = 30f * tapa - 8f * abre;
                    if (u > 0.2f && u < 0.9f) p.mostrar |= 1u << 1;
                    break;
                }
                case "irregulares-03":   // deja el maletin, saca los dos fusiles cruzando los brazos, los abre en cruz y cuenta billetes
                {
                    float deja = Pulso(u, 0f, 0.1f, 0.14f, 0.22f), saca = Pulso(u, 0.2f, 0.32f, 0.36f, 0.46f);
                    float cruz = Pulso(u, 0.4f, 0.52f, 0.62f, 0.72f), cuenta = Pulso(u, 0.68f, 0.78f, 0.92f, 1f);
                    var d = V(0.16f, -0.16f, 0.14f); var i = V(-0.19f, -0.24f, 0.02f);
                    i = L(i, V(-0.2f, -0.45f, 0.1f), deja);
                    d = L(d, V(-0.1f, 0.22f, -0.07f), saca); i = L(i, V(0.1f, 0.19f, -0.07f), saca);
                    d = L(d, V(0.42f, 0.02f, 0.06f), cruz); i = L(i, V(-0.42f, 0.02f, 0.06f), cruz);
                    float pulgar = cuenta * PoseSoldado.Onda01(u, 16f);
                    d = L(d, V(0.0f + 0.04f * pulgar, -0.11f, 0.19f), cuenta); i = L(i, V(-0.06f, -0.12f, 0.19f), cuenta);
                    p.manoD.Poner(d.x, d.y, d.z); p.manoI.Poner(i.x, i.y, i.z);
                    p.torsoX += 34f * deja - 6f * cruz; p.caida = 0.09f * deja; p.cabezaX = 28f * cuenta + 12f * deja;
                    p.pieD.Poner(0.09f + 0.07f * cruz, 0f, -0.03f); p.pieI.Poner(-0.09f - 0.07f * cruz, 0f, 0.03f);
                    if (u > 0.34f && u < 0.68f) p.mostrar |= 1u << 1;
                    if (cuenta > 0.4f) p.mostrar |= 1u << 2;
                    break;
                }
                case "irregulares-04":   // se hunde en el tonel, asoma los ojos, pasitos de rodillas, saca la tenaza y vuelve adentro
                {
                    float hundido = Pulso(u, 0f, 0.14f, 0.28f, 0.42f) + PoseSoldado.Tramo(u, 0.86f, 0.96f) - PoseSoldado.Tramo(u, 0.96f, 1f);
                    float pasos = Pulso(u, 0.42f, 0.48f, 0.64f, 0.7f), corta = Pulso(u, 0.68f, 0.74f, 0.82f, 0.88f);
                    float fase = (u - 0.42f) * 14f;
                    p.caida = 0.21f * hundido + 0.1f * pasos;
                    p.avance = 0.04f * pasos * Mathf.Sin(fase * Mathf.PI);
                    p.pieD.Poner(0.08f, 0.07f * pasos * Mathf.Max(0f, Mathf.Sin(fase * Mathf.PI)), 0.09f * pasos * Mathf.Sin(fase * Mathf.PI));
                    p.pieI.Poner(-0.08f, 0.07f * pasos * Mathf.Max(0f, -Mathf.Sin(fase * Mathf.PI)), -0.09f * pasos * Mathf.Sin(fase * Mathf.PI));
                    p.cabezaX = 40f * hundido - 6f * Pulso(u, 0.3f, 0.36f, 0.4f, 0.44f);
                    p.cabezaY = 45f * PoseSoldado.Onda(Mathf.Clamp01((u - 0.3f) / 0.12f), 1f);
                    p.torsoZ = 7f * pasos * Mathf.Sin(fase * Mathf.PI);
                    var d = L(V(0.07f, -0.14f, 0.07f), V(0.42f + 0.03f * PoseSoldado.Onda(u, 22f) * corta, -0.06f, 0.1f), corta);
                    p.manoD.Poner(d.x, d.y, d.z); p.manoI.Poner(-0.07f, -0.14f, 0.07f);
                    if (corta > 0.3f) p.mostrar |= 1u << 1;
                    break;
                }
                case "irregulares-05":   // tres tirones de campana con todo el brazo, visera y ronda en cuadrado
                {
                    float tira = Pulso(u, 0f, 0.05f, 0.36f, 0.42f), golpe = tira * PoseSoldado.Onda01(u / 0.39f, 3f);
                    float visera = Pulso(u, 0.4f, 0.46f, 0.52f, 0.58f), ronda = Pulso(u, 0.56f, 0.6f, 0.96f, 1f);
                    var d = V(0.16f, -0.26f, 0.04f);
                    d = L(d, L(V(0.2f, 0.22f, 0.12f), V(0.22f, -0.28f, 0.1f), golpe), tira);
                    d = L(d, V(0.04f, 0.2f, 0.15f), visera);
                    p.manoD.Poner(d.x, d.y, d.z); p.manoI.Poner(-0.21f, -0.08f + 0.04f * visera, 0.12f);
                    p.torsoX += 14f * golpe; p.torsoY = 25f * visera * PoseSoldado.Onda(u, 6f); p.cabezaX = -8f * visera + 10f * golpe;
                    // cuatro lados del cuadrado: adelante, derecha, atras, izquierda
                    float s = Mathf.Clamp01((u - 0.58f) / 0.4f) * 4f; int lado = Mathf.Min(3, (int)s); float k = PoseSoldado.Suave(s - lado);
                    var a = Esquina(lado); var b = Esquina(lado + 1); var c = L(a, b, k);
                    p.lado = c.x * ronda; p.avance = c.z * ronda; p.cabezaY = 60f * ronda * PoseSoldado.Onda(Mathf.Clamp01((u - 0.58f) / 0.4f), 2f);
                    float alza = 0.05f * ronda * Mathf.Sin(Mathf.PI * k);
                    p.pieD.Poner(0.09f + c.x * ronda, lado % 2 == 0 ? alza : 0f, c.z * ronda - 0.02f);
                    p.pieI.Poner(-0.09f + c.x * ronda, lado % 2 == 1 ? alza : 0f, c.z * ronda + 0.02f);
                    break;
                }
                case "irregulares-06":   // se le cae el cargador, se agacha, atrapa el casco, trastabilla y queda firme temblando
                {
                    float busca = Pulso(u, 0.08f, 0.2f, 0.28f, 0.36f), casco = Pulso(u, 0.32f, 0.4f, 0.48f, 0.56f);
                    float tropieza = Pulso(u, 0.52f, 0.6f, 0.66f, 0.74f), firme = Pulso(u, 0.72f, 0.8f, 0.94f, 1f);
                    float tiembla = firme * PoseSoldado.Onda(u, 30f);
                    var d = V(0.04f, -0.08f, 0.13f); var i = V(-0.04f, -0.02f, 0.14f);
                    i = L(i, V(-0.07f, -0.44f, 0.22f), busca);
                    d = L(d, V(0.1f, 0.26f, 0.08f), casco); i = L(i, V(-0.1f, 0.26f, 0.08f), casco);
                    d = L(d, V(0.36f, 0.1f, 0.05f), tropieza); i = L(i, V(-0.3f, -0.18f, 0.1f), tropieza);
                    d = L(d, V(0.15f, -0.3f, 0.01f), firme); i = L(i, V(-0.15f, -0.3f, 0.01f), firme);
                    p.manoD.Poner(d.x + 0.012f * tiembla, d.y, d.z); p.manoI.Poner(i.x - 0.012f * tiembla, i.y, i.z);
                    p.caida = 0.17f * busca + 0.05f * casco; p.lado = -0.14f * tropieza;
                    p.torsoX += 36f * busca - 10f * firme; p.torsoZ = -6f + 24f * tropieza + 2f * tiembla;
                    p.cabezaX = 26f * busca + 32f * casco - 8f * firme; p.cabezaY = 30f * tropieza + 5f * tiembla;
                    float cruza = Mathf.Sin(Mathf.PI * Mathf.Clamp01(tropieza));
                    p.pieD.Poner(0.09f - 0.12f * tropieza, 0.11f * cruza, 0.05f * tropieza);
                    p.pieI.Poner(-0.09f - 0.2f * tropieza, 0f, -0.05f * tropieza);
                    if (u > 0.12f && u < 0.34f) p.mostrar |= 1u << 1;
                    break;
                }
            }
        }

        static Vector3 Esquina(int i)
        {
            switch (i % 4) { case 1: return new Vector3(0f, 0f, 0.1f); case 2: return new Vector3(0.1f, 0f, 0.1f); case 3: return new Vector3(0.1f, 0f, 0f); default: return Vector3.zero; }
        }

        public override void Atacar(FichaDeSoldado f, float t, ref PoseSoldado p)
        {
            float subir = PoseSoldado.Suave(t / Mathf.Max(0.1f, f.Aviso));
            float golpe = t > f.Aviso ? Mathf.Max(0f, PoseSoldado.Onda(t - f.Aviso, 5f)) : 0f;
            switch (f.Id)
            {
                case "irregulares-01":   // escopeta a la cadera con la horca adelante
                    p.manoD.Poner(0.11f, -0.18f, 0.14f - 0.05f * golpe, subir); p.manoI.Poner(-0.14f, -0.05f, 0.2f, subir);
                    p.torsoX += 14f * subir - 10f * golpe; p.pieI.Poner(-0.1f, 0f, 0.14f, subir); p.pieD.Poner(0.1f, 0f, -0.1f, subir);
                    break;
                case "irregulares-03":   // un fusil a cada lado, en cruz
                    p.mostrar |= 1u << 1;
                    p.manoD.Poner(0.42f, 0.02f, 0.06f - 0.03f * golpe, subir); p.manoI.Poner(-0.42f, 0.02f, 0.06f - 0.03f * golpe, subir);
                    p.pieD.Poner(0.16f, 0f, -0.03f, subir); p.pieI.Poner(-0.16f, 0f, 0.03f, subir); p.caida = 0.04f * subir;
                    break;
                case "irregulares-04":   // tijeretazo bajo y lateral
                    p.mostrar |= 1u << 1;
                    p.manoD.Poner(0.3f, -0.1f, 0.2f, subir); p.manoI.Poner(-0.07f, -0.14f, 0.07f, subir); p.torsoY += 20f * subir - 14f * golpe;
                    break;
                case "irregulares-05":   // planta el farol y tira con el fusil a la cara
                    p.manoD.Poner(0.1f, 0.0f, 0.15f - 0.03f * golpe, subir); p.manoI.Poner(-0.14f, -0.04f, 0.18f, subir);
                    p.torsoX += 4f * subir - 6f * golpe; p.torsoY += 24f * subir; p.cabezaY += -18f * subir;
                    break;
                case "irregulares-06":   // apunta con los codos pegados, encogido
                    Encarar(ref p, subir, golpe);
                    p.caida = 0.05f * subir; p.torsoX += 8f * subir; p.cabezaX += 10f * subir;
                    break;
                default:
                    Encarar(ref p, subir, golpe);
                    break;
            }
        }
    }
}
