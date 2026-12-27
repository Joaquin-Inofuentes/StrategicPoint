using UnityEngine;
using SP.Vida;

namespace SP.Vida.Tropa
{
    // Sanidad y logistica: nadie lleva arma a la vista; cada tipo se reconoce por lo que transporta.
    [FamiliaVida("sanidad", "soldados")]
    public sealed class FamiliaSanidad : FamiliaDeVista
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static float T(float u, float a, float b) => PoseSoldado.Tramo(u, a, b);
        // Sube entre a y b, se mantiene y baja entre c y d.
        static float Meseta(float u, float a, float b, float c, float d) => T(u, a, b) - T(u, c, d);

        public override void Equipar(FichaDeSoldado f, Equipo e)
        {
            e.OcultaArmaDelJuego = true;
            switch (f.Id)
            {
                case "sanidad-01":   // mochila sanitaria con alas abiertas y percha de suero que sube sobre la cabeza
                    e.Caja(Hueso.Pecho, 0.22f, 0.24f, 0.15f, V(0f, -0.02f, -0.17f), Tinta.Blanco);
                    e.Caja(Hueso.Pecho, 0.035f, 0.13f, 0.01f, V(0f, -0.02f, -0.25f), Tinta.Rojo);
                    e.Caja(Hueso.Pecho, 0.13f, 0.035f, 0.01f, V(0f, -0.02f, -0.25f), Tinta.Rojo);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        e.Caja(Hueso.Pecho, 0.15f, 0.2f, 0.03f, V(s * 0.19f, -0.02f, -0.16f), Tinta.Blanco, V(0f, s * 24f, 0f));
                        e.Caja(Hueso.Pecho, 0.035f, 0.12f, 0.035f, V(s * 0.25f, -0.02f, -0.13f), Tinta.Rojo);
                        e.Caja(Hueso.Pecho, 0.06f, 0.1f, 0.035f, V(s * 0.065f, 0.48f, -0.14f), s < 0 ? Tinta.Rojo : Tinta.Celeste);
                    }
                    e.Barra(Hueso.Pecho, V(0f, 0.05f, -0.2f), V(0f, 0.62f, -0.15f), 0.011f, Tinta.Metal);
                    e.Barra(Hueso.Pecho, V(-0.09f, 0.57f, -0.15f), V(0.09f, 0.57f, -0.15f), 0.009f, Tinta.Metal);
                    e.Cono(Hueso.Cabeza, 0.085f, 0.06f, 0.055f, V(0f, 0.11f, 0f), Tinta.Blanco);
                    e.Caja(Hueso.Cabeza, 0.02f, 0.05f, 0.01f, V(0f, 0.11f, 0.082f), Tinta.Rojo);
                    e.Caja(Hueso.ManoD, 0.19f, 0.11f, 0.07f, V(-0.06f, -0.07f, 0.02f), Tinta.Rojo);   // maletin
                    e.Caja(Hueso.ManoD, 0.05f, 0.05f, 0.075f, V(-0.06f, -0.07f, 0.02f), Tinta.Blanco);
                    break;

                case "sanidad-02":   // camilla de varas: dos pertigas largas de los hombros al piso y la lona en triangulo
                    for (int s = -1; s <= 1; s += 2)
                    {
                        e.Barra(Hueso.Pecho, V(s * 0.13f, 0.02f, 0.2f), V(s * 0.23f, -0.62f, -0.72f), 0.018f, Tinta.Madera);
                        e.Cilindro(Hueso.Pecho, 0.03f, 0.05f, V(s * 0.23f, -0.63f, -0.73f), Tinta.Goma, V(0f, 0f, 90f));
                    }
                    for (int i = 0; i < 6; i++)
                    {
                        float k = i / 6f;
                        e.Caja(Hueso.Pecho, 0.22f + 0.22f * k, 0.014f, 0.125f, V(0f, -0.18f - 0.39f * k, -0.085f - 0.555f * k), i == 3 ? Tinta.Rojo : Tinta.Lona, V(35f, 0f, 0f));
                    }
                    e.Caja(Hueso.Cabeza, 0.17f, 0.05f, 0.18f, V(0f, 0.1f, 0f), Tinta.Gris, default, 0.02f);
                    break;

                case "sanidad-03":   // balancin sobre los hombros con dos cajones colgando a la altura de las rodillas
                    e.Barra(Hueso.Pecho, V(-0.52f, 0.1f, -0.07f), V(0.52f, 0.1f, -0.07f), 0.022f, Tinta.Madera);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        e.Barra(Hueso.Pecho, V(s * 0.49f, 0.1f, -0.07f), V(s * 0.42f, -0.34f, -0.07f), 0.007f, Tinta.GrisOscuro);
                        e.Barra(Hueso.Pecho, V(s * 0.49f, 0.1f, -0.07f), V(s * 0.55f, -0.34f, -0.07f), 0.007f, Tinta.GrisOscuro);
                        e.Caja(Hueso.Pecho, 0.17f, 0.15f, 0.24f, V(s * 0.485f, -0.41f, -0.07f), Tinta.OlivaOscuro);
                        e.Caja(Hueso.Pecho, 0.175f, 0.03f, 0.245f, V(s * 0.485f, -0.38f, -0.07f), Tinta.Amarillo);
                        for (int i = -1; i <= 1; i++) e.Caja(Hueso.Pecho, 0.03f, 0.07f, 0.05f, V(s * 0.485f, -0.31f, -0.07f + i * 0.07f), Tinta.Laton);
                    }
                    e.Caja(Hueso.Cadera, 0.3f, 0.09f, 0.2f, V(0f, 0f, 0f), Tinta.Cuero);
                    e.Cono(Hueso.Cabeza, 0.085f, 0.085f, 0.04f, V(0f, 0.11f, 0f), Tinta.Marron);
                    e.Prop(1);   // cargador en la mano que lanza
                    e.Caja(Hueso.ManoD, 0.04f, 0.09f, 0.05f, V(0f, -0.03f, 0.01f), Tinta.Negro);
                    e.SinProp();
                    e.Prop(2);
                    e.Caja(Hueso.ManoI, 0.04f, 0.09f, 0.05f, V(0f, -0.03f, 0.01f), Tinta.Negro);
                    e.SinProp();
                    break;

                case "sanidad-04":   // antena de cuadro en rombo sobre la cabeza, radio y bobina en la cintura, auriculares
                    e.Barra(Hueso.Pecho, V(0f, 0f, -0.13f), V(0f, 0.3f, -0.11f), 0.012f, Tinta.Metal);
                    e.Barra(Hueso.Pecho, V(0f, 0.3f, -0.11f), V(-0.31f, 0.61f, -0.11f), 0.013f, Tinta.Laton);
                    e.Barra(Hueso.Pecho, V(-0.31f, 0.61f, -0.11f), V(0f, 0.92f, -0.11f), 0.013f, Tinta.Laton);
                    e.Barra(Hueso.Pecho, V(0f, 0.92f, -0.11f), V(0.31f, 0.61f, -0.11f), 0.013f, Tinta.Laton);
                    e.Barra(Hueso.Pecho, V(0.31f, 0.61f, -0.11f), V(0f, 0.3f, -0.11f), 0.013f, Tinta.Laton);
                    e.Barra(Hueso.Pecho, V(-0.31f, 0.61f, -0.11f), V(0.31f, 0.61f, -0.11f), 0.006f, Tinta.Violeta);
                    e.Caja(Hueso.Cadera, 0.22f, 0.15f, 0.11f, V(0f, 0.03f, -0.13f), Tinta.Violeta);
                    e.Cilindro(Hueso.Cadera, 0.07f, 0.06f, V(0.16f, 0.01f, -0.04f), Tinta.Negro, V(0f, 0f, 90f));
                    for (int s = -1; s <= 1; s += 2) e.Cilindro(Hueso.Cabeza, 0.052f, 0.05f, V(s * 0.085f, 0.04f, 0f), Tinta.Negro, V(0f, 0f, 90f));
                    e.Barra(Hueso.Cabeza, V(-0.085f, 0.07f, 0f), V(0f, 0.135f, 0f), 0.011f, Tinta.Negro);
                    e.Barra(Hueso.Cabeza, V(0f, 0.135f, 0f), V(0.085f, 0.07f, 0f), 0.011f, Tinta.Negro);
                    break;

                case "sanidad-05":   // portacargas en T: torre de bultos, tabla ancha con ollas en las puntas y manta arriba
                    e.Barra(Hueso.Pecho, V(-0.09f, -0.22f, -0.15f), V(-0.09f, 0.36f, -0.17f), 0.016f, Tinta.Madera);
                    e.Barra(Hueso.Pecho, V(0.09f, -0.22f, -0.15f), V(0.09f, 0.36f, -0.17f), 0.016f, Tinta.Madera);
                    e.Caja(Hueso.Pecho, 0.25f, 0.15f, 0.17f, V(0f, -0.1f, -0.21f), Tinta.Caqui, default, 0.03f);
                    e.Caja(Hueso.Pecho, 0.22f, 0.14f, 0.16f, V(0.01f, 0.05f, -0.21f), Tinta.Marron, V(0f, 8f, 0f), 0.03f);
                    e.Caja(Hueso.Pecho, 0.2f, 0.13f, 0.15f, V(-0.01f, 0.19f, -0.2f), Tinta.Desierto, V(0f, -6f, 0f), 0.03f);
                    e.Caja(Hueso.Pecho, 0.68f, 0.035f, 0.14f, V(0f, 0.34f, -0.18f), Tinta.Madera);
                    e.Cilindro(Hueso.Pecho, 0.065f, 0.4f, V(0f, 0.42f, -0.18f), Tinta.Verde, V(0f, 0f, 90f), 10);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        e.Barra(Hueso.Pecho, V(s * 0.31f, 0.34f, -0.18f), V(s * 0.31f, 0.2f, -0.18f), 0.006f, Tinta.GrisOscuro);
                        e.Cono(Hueso.Pecho, 0.065f, 0.08f, 0.11f, V(s * 0.31f, 0.14f, -0.18f), Tinta.Metal);
                    }
                    e.Caja(Hueso.Cabeza, 0.2f, 0.02f, 0.2f, V(0f, 0.095f, 0f), Tinta.Desierto);
                    break;

                case "sanidad-06":   // carretilla motorizada delante: plataforma, dos ruedas grandes, manubrio ancho y banderin
                    e.Caja(Hueso.Piso, 0.34f, 0.045f, 0.56f, V(0f, 0.19f, 0.66f), Tinta.Azul);
                    e.Caja(Hueso.Piso, 0.34f, 0.12f, 0.035f, V(0f, 0.27f, 0.93f), Tinta.Azul);
                    e.Caja(Hueso.Piso, 0.2f, 0.12f, 0.13f, V(0f, 0.1f, 0.47f), Tinta.GrisOscuro);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        e.Cilindro(Hueso.Piso, 0.16f, 0.07f, V(s * 0.23f, 0.16f, 0.75f), Tinta.Goma, V(0f, 0f, 90f), 12);
                        e.Cilindro(Hueso.Piso, 0.06f, 0.08f, V(s * 0.23f, 0.16f, 0.75f), Tinta.Metal, V(0f, 0f, 90f), 8);
                        e.Barra(Hueso.Piso, V(s * 0.12f, 0.2f, 0.42f), V(s * 0.12f, 0.56f, 0.27f), 0.015f, Tinta.Metal);
                        e.Cilindro(Hueso.Piso, 0.024f, 0.09f, V(s * 0.21f, 0.57f, 0.26f), Tinta.Negro, V(0f, 0f, 90f));
                    }
                    e.Barra(Hueso.Piso, V(-0.23f, 0.57f, 0.26f), V(0.23f, 0.57f, 0.26f), 0.015f, Tinta.Metal);
                    e.Barra(Hueso.Piso, V(0.17f, 0.2f, 0.92f), V(0.17f, 0.5f, 0.95f), 0.008f, Tinta.Metal);
                    e.Caja(Hueso.Piso, 0.008f, 0.09f, 0.16f, V(0.17f, 0.46f, 1.03f), Tinta.Naranja);
                    e.Caja(Hueso.Cabeza, 0.17f, 0.045f, 0.03f, V(0f, 0.07f, 0.085f), Tinta.Celeste);
                    e.Cono(Hueso.Cabeza, 0.095f, 0.05f, 0.07f, V(0f, 0.11f, -0.01f), Tinta.Cuero);
                    break;
            }
        }

        static void Manos(ref PoseSoldado p, Vector3 der, Vector3 izq) { p.manoD.Poner(der.x, der.y, der.z); p.manoI.Poner(izq.x, izq.y, izq.z); }

        public override void Porte(FichaDeSoldado f, float t, float metros, ref PoseSoldado p)
        {
            switch (f.Id)
            {
                case "sanidad-01": Manos(ref p, V(0.07f, -0.21f, 0.17f), V(-0.06f, -0.21f, 0.17f)); break;
                case "sanidad-02": Manos(ref p, V(0.14f, -0.05f, 0.18f), V(-0.14f, -0.05f, 0.18f)); p.torsoX += 16f; p.cabezaX -= 10f; break;
                case "sanidad-03": Manos(ref p, V(0.24f, 0.09f, 0.07f), V(-0.24f, 0.09f, 0.07f)); break;
                case "sanidad-04": Manos(ref p, V(0.11f, 0.11f, 0.05f), V(-0.14f, 0.21f, 0.03f)); p.torsoZ += 4f; break;
                case "sanidad-05": Manos(ref p, V(0.1f, -0.03f, 0.1f), V(-0.1f, -0.03f, 0.1f)); p.torsoX += 14f; p.cabezaX -= 12f; break;
                case "sanidad-06": Manos(ref p, V(0.19f, -0.2f, 0.23f), V(-0.19f, -0.2f, 0.23f)); p.torsoX += 8f; break;
            }
        }

        public override float DuracionPropio(FichaDeSoldado f)
        {
            switch (f.Id)
            {
                case "sanidad-01": return 3.8f; case "sanidad-02": return 2.6f; case "sanidad-03": return 2.4f;
                case "sanidad-04": return 3.0f; case "sanidad-05": return 3.6f; default: return 1.8f;
            }
        }

        // Pies girados con el cuerpo (al rotar entero no quedan cruzados) y levantados un poco mientras gira.
        static void PiesGirados(ref PoseSoldado p, float grados, float alza)
        {
            var q = Quaternion.Euler(0f, grados, 0f);
            Vector3 d = q * new Vector3(0.075f, 0f, 0.01f), i = q * new Vector3(-0.075f, 0f, -0.01f);
            float paso = Mathf.Sin(grados * Mathf.Deg2Rad * 4f);
            p.pieD.Poner(d.x, Mathf.Max(0f, paso) * alza, d.z); p.pieI.Poner(i.x, Mathf.Max(0f, -paso) * alza, i.z);
        }

        public override void Propio(FichaDeSoldado f, float t, ref PoseSoldado p)
        {
            float u = Mathf.Repeat(t / DuracionPropio(f), 1f);
            switch (f.Id)
            {
                case "sanidad-01":   // rodilla en tierra, compresiones, sube la bolsa de suero, toma el pulso y mira el reloj
                {
                    float rodilla = Meseta(u, 0f, 0.12f, 0.9f, 1f);
                    p.caida = 0.21f * rodilla;
                    p.pieD.Poner(0.09f, 0f, -0.2f, rodilla); p.pieI.Poner(-0.1f, 0f, 0.13f, rodilla);
                    float comprime = Meseta(u, 0.08f, 0.15f, 0.48f, 0.54f);
                    float golpe = comprime > 0f ? PoseSoldado.Onda01(Mathf.Clamp01((u - 0.12f) / 0.4f), 4f) : 0f;
                    float bolsa = Meseta(u, 0.52f, 0.62f, 0.84f, 0.94f), reloj = Meseta(u, 0.66f, 0.71f, 0.78f, 0.83f);
                    var der = V(0.07f, -0.21f, 0.17f); var izq = V(-0.06f, -0.21f, 0.17f);
                    der = Vector3.Lerp(der, V(0.025f, -0.2f - 0.09f * golpe, 0.25f), comprime);
                    izq = Vector3.Lerp(izq, V(-0.025f, -0.18f - 0.09f * golpe, 0.25f), comprime);
                    izq = Vector3.Lerp(izq, V(-0.13f, 0.33f, 0.09f), bolsa);
                    der = Vector3.Lerp(der, V(0.04f, -0.24f, 0.24f), bolsa);
                    Manos(ref p, der, izq);
                    p.torsoX = 34f * comprime + 9f * golpe * comprime + 12f * bolsa;
                    p.cabezaX = 14f * comprime - 12f * bolsa + 40f * reloj; p.cabezaY = -18f * bolsa + 40f * reloj;
                    break;
                }
                case "sanidad-02":   // tiende la lona hacia atras por el piso, tira, se endereza y avanza a pasos largos mirando atras
                {
                    float abajo = Meseta(u, 0f, 0.14f, 0.34f, 0.46f), atras = Meseta(u, 0.12f, 0.24f, 0.26f, 0.36f);
                    float marcha = Meseta(u, 0.46f, 0.54f, 0.9f, 0.98f);
                    float fase = Mathf.Clamp01((u - 0.48f) / 0.46f);
                    float zancada = PoseSoldado.Onda(fase, 2f) * marcha;
                    p.caida = 0.17f * abajo + 0.05f * marcha;
                    var der = Vector3.Lerp(V(0.14f, -0.05f, 0.18f), V(0.17f, -0.3f, 0.24f), abajo);
                    der = Vector3.Lerp(der, V(0.2f, -0.29f, -0.16f), atras);
                    var izq = V(-der.x, der.y, der.z);
                    float tira = Meseta(u, 0.28f, 0.36f, 0.42f, 0.5f);
                    der = Vector3.Lerp(der, V(0.04f, -0.12f, 0.15f), tira); izq = Vector3.Lerp(izq, V(-0.04f, -0.12f, 0.15f), tira);
                    Manos(ref p, der, izq);
                    p.torsoX = 16f + 34f * abajo + 24f * marcha - 16f * tira;
                    p.cabezaX = -10f - 15f * marcha;
                    p.cabezaY = 75f * (Meseta(u, 0.54f, 0.6f, 0.63f, 0.69f) - Meseta(u, 0.74f, 0.8f, 0.83f, 0.89f));
                    float abre = Mathf.Max(abajo, marcha);
                    p.pieD.Poner(0.09f, Mathf.Max(0f, PoseSoldado.Onda(fase + 0.25f, 2f)) * 0.1f * marcha, 0.25f * zancada, abre);
                    p.pieI.Poner(-0.09f, Mathf.Max(0f, -PoseSoldado.Onda(fase + 0.25f, 2f)) * 0.1f * marcha, -0.25f * zancada, abre);
                    break;
                }
                case "sanidad-03":   // presenta un cajon y el otro girando, lanza cargadores hacia atras y acomoda la pertiga
                {
                    float giro = 95f * (Meseta(u, 0.02f, 0.14f, 0.18f, 0.3f) - Meseta(u, 0.22f, 0.34f, 0.38f, 0.48f));
                    p.giro = giro; PiesGirados(ref p, giro, 0.05f);
                    float lanzaD = Meseta(u, 0.5f, 0.57f, 0.59f, 0.66f), lanzaI = Meseta(u, 0.64f, 0.71f, 0.73f, 0.8f);
                    float salto = Meseta(u, 0.82f, 0.87f, 0.89f, 0.95f);
                    var der = V(0.24f, 0.09f, 0.07f); var izq = V(-0.24f, 0.09f, 0.07f);
                    der = Vector3.Lerp(der, V(0.09f, 0.2f, -0.12f), lanzaD); izq = Vector3.Lerp(izq, V(-0.09f, 0.2f, -0.12f), lanzaI);
                    der.y += 0.09f * salto; izq.y += 0.09f * salto;
                    Manos(ref p, der, izq);
                    p.caida = 0.035f * salto;
                    p.torsoX = -12f * (lanzaD + lanzaI) + 8f * salto; p.torsoY = 18f * (lanzaD - lanzaI);
                    p.cabezaY = -0.25f * giro + 35f * (lanzaI - lanzaD);
                    if (lanzaD > 0.2f) p.mostrar |= 1u << 1;
                    if (lanzaI > 0.2f) p.mostrar |= 1u << 2;
                    break;
                }
                case "sanidad-04":   // orienta el rombo girando sobre los talones por cuartos, lo ladea, ajusta el dial y asiente
                {
                    float giro = 90f * (T(u, 0.04f, 0.12f) + T(u, 0.19f, 0.27f) + T(u, 0.34f, 0.42f) + T(u, 0.49f, 0.57f));
                    p.giro = giro; PiesGirados(ref p, giro, 0.04f);
                    float alto = Meseta(u, 0f, 0.08f, 0.58f, 0.66f), dial = Meseta(u, 0.62f, 0.7f, 0.9f, 0.98f);
                    float ladea = PoseSoldado.Onda(Mathf.Clamp01(u / 0.6f), 4f) * alto;
                    var der = V(0.11f, 0.11f, 0.05f); var izq = V(-0.14f, 0.21f, 0.03f);
                    der = Vector3.Lerp(der, V(0.15f, 0.28f + 0.07f * ladea, 0.08f), alto);
                    izq = Vector3.Lerp(izq, V(-0.15f, 0.28f - 0.07f * ladea, 0.08f), alto);
                    float perilla = PoseSoldado.Onda(Mathf.Clamp01((u - 0.68f) / 0.24f), 4f) * dial;
                    der = Vector3.Lerp(der, V(0.1f + 0.035f * perilla, -0.24f, 0.14f), dial);
                    Manos(ref p, der, izq);
                    p.torsoZ = 4f + 13f * ladea; p.torsoX = 9f * dial;
                    p.cabezaX = -12f * alto + 14f * dial + 9f * PoseSoldado.Onda(Mathf.Clamp01((u - 0.68f) / 0.24f), 5f) * dial;
                    break;
                }
                case "sanidad-05":   // se sienta hacia atras, suelta correas, baja tres bultos en semicirculo, se seca y se incorpora
                {
                    float sentado = T(u, 0f, 0.09f) - 0.55f * T(u, 0.76f, 0.83f) - 0.45f * T(u, 0.9f, 0.98f);
                    float suelta = Meseta(u, 0.08f, 0.13f, 0.17f, 0.22f), baja = Meseta(u, 0.2f, 0.28f, 0.6f, 0.68f);
                    float arco = T(u, 0.26f, 0.6f);
                    float golpe = baja * PoseSoldado.Onda01(Mathf.Clamp01((u - 0.26f) / 0.36f), 3f);
                    float seca = Meseta(u, 0.64f, 0.7f, 0.73f, 0.78f), rodillas = Meseta(u, 0.77f, 0.83f, 0.91f, 0.97f);
                    p.caida = 0.22f * sentado; p.avance = -0.07f * sentado;
                    p.pieD.Poner(0.14f, 0f, 0.08f, sentado); p.pieI.Poner(-0.14f, 0f, 0.08f, sentado);
                    var der = V(0.1f, -0.03f, 0.1f); var izq = V(-0.1f, -0.03f, 0.1f);
                    der = Vector3.Lerp(der, V(0.24f, -0.08f, 0.08f), suelta); izq = Vector3.Lerp(izq, V(-0.24f, -0.08f, 0.08f), suelta);
                    float y = -0.14f - 0.13f * golpe;
                    der = Vector3.Lerp(der, V(0.09f, y, 0.24f), baja); izq = Vector3.Lerp(izq, V(-0.09f, y, 0.24f), baja);
                    der = Vector3.Lerp(der, V(0.02f + 0.06f * PoseSoldado.Onda(Mathf.Clamp01((u - 0.68f) / 0.08f), 2f), 0.16f, 0.12f), seca);
                    der = Vector3.Lerp(der, V(0.11f, -0.33f, 0.14f), rodillas); izq = Vector3.Lerp(izq, V(-0.11f, -0.33f, 0.14f), rodillas);
                    Manos(ref p, der, izq);
                    p.torsoY = Mathf.Lerp(75f, -75f, arco) * baja;
                    p.torsoX = 14f * (1f - sentado) - 12f * sentado + 30f * golpe + 36f * rodillas;
                    p.cabezaX = -8f * seca + 18f * baja - 12f * rodillas;
                    break;
                }
                case "sanidad-06":   // tira de la cuerda de arranque, vibra, toma el manubrio y arranca a pisotones inclinandose
                {
                    float toma = Meseta(u, 0f, 0.1f, 0.3f, 0.4f), tiron = T(u, 0.1f, 0.2f);
                    float vibra = Meseta(u, 0.22f, 0.27f, 0.42f, 0.47f) * PoseSoldado.Onda(u, 14f);
                    float patina = Meseta(u, 0.44f, 0.52f, 0.9f, 0.98f);
                    float fase = Mathf.Clamp01((u - 0.48f) / 0.44f);
                    float empuje = PoseSoldado.Onda(fase, 2f) * patina;
                    float vira = PoseSoldado.Onda(fase, 1f) * patina;
                    var der = V(0.19f, -0.2f, 0.23f); var izq = V(-0.19f, -0.2f, 0.23f);
                    der = Vector3.Lerp(der, Vector3.Lerp(V(-0.06f, -0.3f, 0.2f), V(0.26f, 0.1f, -0.06f), tiron), toma);
                    der.y += 0.014f * vibra; izq.y += 0.014f * vibra;
                    Manos(ref p, der, izq);
                    p.torsoX = 8f + 14f * toma * (1f - tiron) - 14f * toma * tiron + 16f * patina + 3f * vibra;
                    p.torsoY = 34f * toma * (tiron - 0.5f);
                    p.torsoZ = 20f * vira; p.lado = 0.04f * vira; p.cabezaX = 22f * patina; p.caida = 0.05f * patina;
                    p.pieI.Poner(-0.09f, 0f, 0.06f, patina);
                    p.pieD.Poner(0.11f, Mathf.Max(0f, PoseSoldado.Onda(fase + 0.25f, 2f)) * 0.11f * patina, -0.08f + 0.2f * empuje, patina);
                    break;
                }
            }
        }

        public override void Atacar(FichaDeSoldado f, float t, ref PoseSoldado p)
        {
            Porte(f, t, 0f, ref p);
            float fin = DuracionAtaque(f);
            float sube = PoseSoldado.Suave(t / Mathf.Max(0.1f, f.Aviso)) * Mathf.Clamp01((fin - t) * 4f);
            float golpe = T(t, f.Aviso, f.Aviso + 0.15f) * Mathf.Clamp01((fin - t) * 4f);
            // Sin fusil: un empujon (o bocinazo) con lo que cada uno lleva encima.
            switch (f.Id)
            {
                case "sanidad-01":   // palma al frente, pidiendo alto el fuego
                    p.manoI.Poner(-0.05f, Mathf.Lerp(-0.21f, 0.05f, sube), Mathf.Lerp(0.17f, 0.3f, golpe)); p.torsoX += 10f * golpe; break;
                case "sanidad-02": p.torsoY += -30f * sube + 60f * golpe; p.torsoX += 10f * golpe; break;   // varazo de costado
                case "sanidad-03": p.torsoY += 45f * sube - 80f * golpe; p.cabezaY += -30f * sube + 50f * golpe; break;
                case "sanidad-04": var mano = Vector3.Lerp(p.manoD.pos, V(0.1f, -0.02f, Mathf.Lerp(0.12f, 0.31f, golpe)), sube); p.manoD.Poner(mano.x, mano.y, mano.z); p.torsoY += 20f * sube; break;
                case "sanidad-05": p.torsoX += -10f * sube + 34f * golpe; p.cabezaX += 10f * golpe; break;   // cargada de espalda
                default: p.manoI.Poner(-0.04f, Mathf.Lerp(-0.2f, 0.02f, sube) - 0.08f * golpe, 0.24f); p.torsoX += 14f * golpe; break;
            }
        }
    }
}
