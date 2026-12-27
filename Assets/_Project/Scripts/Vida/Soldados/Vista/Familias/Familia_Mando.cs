using UnityEngine;
using SP.Vida;

namespace SP.Vida.Tropa
{
    // Mando: cada uno se reconoce por su insignia (hemicapa y sable, megafono, bandera, paleta, bicicleta, dron).
    [FamiliaVida("mando", "soldados")]
    public sealed class FamiliaMando : FamiliaDeVista
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static float T(float u, float a, float b) => PoseSoldado.Tramo(u, a, b);

        static void Rueda(Equipo e, Vector3 c, float r)
        {
            const int n = 10;
            for (int i = 0; i < n; i++)
            {
                float a = i * Mathf.PI * 2f / n, b = (i + 1) * Mathf.PI * 2f / n;
                e.Barra(Hueso.Pecho, c + V(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0f), c + V(Mathf.Cos(b) * r, Mathf.Sin(b) * r, 0f), 0.014f, Tinta.Goma);
            }
            e.Barra(Hueso.Pecho, c + V(-r, 0f, 0f), c + V(r, 0f, 0f), 0.004f, Tinta.Metal);
            e.Barra(Hueso.Pecho, c + V(0f, -r, 0f), c + V(0f, r, 0f), 0.004f, Tinta.Metal);
        }

        public override void Equipar(FichaDeSoldado f, Equipo e)
        {
            e.OcultaArmaDelJuego = true;
            switch (f.Id)
            {
                case "mando-01":   // hemicapa volada desde el hombro izquierdo, gorra de plato muy ancha, sable y pistola
                    e.Caja(Hueso.Pecho, 0.2f, 0.34f, 0.016f, V(-0.13f, -0.03f, -0.16f), Tinta.Rojo, V(24f, 0f, 0f));
                    e.Caja(Hueso.Pecho, 0.27f, 0.36f, 0.016f, V(-0.16f, -0.35f, -0.33f), Tinta.Rojo, V(32f, 0f, -5f));
                    e.Caja(Hueso.Pecho, 0.12f, 0.035f, 0.14f, V(-0.13f, 0.11f, -0.04f), Tinta.Laton);
                    e.Cilindro(Hueso.Cabeza, 0.085f, 0.05f, V(0f, 0.095f, 0f), Tinta.Azul, default, 10);
                    e.Cilindro(Hueso.Cabeza, 0.15f, 0.025f, V(0f, 0.135f, 0f), Tinta.Azul, default, 10);
                    e.Caja(Hueso.Cabeza, 0.12f, 0.014f, 0.08f, V(0f, 0.08f, 0.11f), Tinta.Negro);
                    e.Cilindro(Hueso.ManoD, 0.036f, 0.016f, V(0f, 0f, 0.045f), Tinta.Laton, V(90f, 0f, 0f));
                    e.Caja(Hueso.ManoD, 0.014f, 0.032f, 0.46f, V(0f, 0f, 0.28f), Tinta.Metal, default, 0.002f);
                    e.Caja(Hueso.ManoI, 0.03f, 0.045f, 0.11f, V(0f, 0f, 0.06f), Tinta.Negro);
                    break;

                case "mando-02":   // sombrero de ala plana, megafono conico, baston bajo el brazo y fusil a la espalda
                    e.Cilindro(Hueso.Cabeza, 0.17f, 0.014f, V(0f, 0.11f, 0f), Tinta.Marron, default, 12);
                    e.Cono(Hueso.Cabeza, 0.085f, 0.045f, 0.09f, V(0f, 0.16f, 0f), Tinta.Marron);
                    e.Barra(Hueso.Pecho, V(-0.15f, -0.04f, -0.24f), V(-0.15f, -0.04f, 0.3f), 0.016f, Tinta.Madera);
                    e.Esfera(Hueso.Pecho, 0.028f, V(-0.15f, -0.04f, 0.3f), Tinta.Laton);
                    e.Caja(Hueso.Pecho, 0.05f, 0.42f, 0.04f, V(0.03f, -0.02f, -0.14f), Tinta.Negro, V(0f, 0f, -32f));
                    e.Prop(1);   // megafono en la boca
                    e.Cono(Hueso.Cabeza, 0.025f, 0.115f, 0.3f, V(0f, 0.02f, 0.27f), Tinta.Blanco, V(90f, 0f, 0f), 10);
                    e.Cilindro(Hueso.Cabeza, 0.12f, 0.025f, V(0f, 0.02f, 0.42f), Tinta.Rojo, V(90f, 0f, 0f), 10);
                    e.SinProp();
                    e.Prop(2);   // fusil encarado
                    e.Caja(Hueso.ManoD, 0.04f, 0.07f, 0.32f, V(0f, 0f, 0.12f), Tinta.Negro);
                    e.SinProp();
                    break;

                case "mando-03":   // asta de tres metros con pano enorme sobre la cabeza y pistola
                    e.Barra(Hueso.Pecho, V(0f, -0.34f, 0.17f), V(0f, 1.05f, 0.17f), 0.015f, Tinta.Madera);
                    e.Cono(Hueso.Pecho, 0.035f, 0f, 0.09f, V(0f, 1.09f, 0.17f), Tinta.Laton);
                    e.Caja(Hueso.Pecho, 0.4f, 0.5f, 0.012f, V(-0.2f, 0.78f, 0.17f), Tinta.Rojo, default, 0.002f);
                    e.Caja(Hueso.Pecho, 0.36f, 0.5f, 0.012f, V(-0.58f, 0.75f, 0.14f), Tinta.Amarillo, V(0f, -10f, -5f), 0.002f);
                    e.Cilindro(Hueso.Cadera, 0.035f, 0.07f, V(0f, 0.02f, 0.13f), Tinta.Cuero);
                    e.Esfera(Hueso.Cabeza, 0.09f, V(0f, 0.08f, 0f), Tinta.Azul);
                    e.Caja(Hueso.ManoI, 0.03f, 0.045f, 0.11f, V(0f, 0f, 0.06f), Tinta.Negro);
                    break;

                case "mando-04":   // paleta de alto, casco blanco con banda, correajes blancos y porra larga
                    e.Cilindro(Hueso.ManoD, 0.018f, 0.2f, V(0f, 0f, 0.1f), Tinta.Blanco, V(90f, 0f, 0f));
                    e.Cilindro(Hueso.ManoD, 0.14f, 0.022f, V(0f, 0f, 0.33f), Tinta.Rojo, default, 12);
                    e.Caja(Hueso.ManoD, 0.17f, 0.03f, 0.04f, V(0f, 0f, 0.33f), Tinta.Blanco);
                    e.Torno(Hueso.Cabeza, 10, V(0f, 0.07f, 0f), Tinta.Blanco, Vector3.zero, new Vector2(0.125f, 0f), new Vector2(0.105f, 0.06f), new Vector2(0.06f, 0.1f), new Vector2(0f, 0.11f));
                    e.Cilindro(Hueso.Cabeza, 0.128f, 0.03f, V(0f, 0.085f, 0f), Tinta.Azul, default, 10);
                    e.Caja(Hueso.Pecho, 0.04f, 0.34f, 0.02f, V(0f, -0.04f, 0.125f), Tinta.Blanco, V(0f, 0f, 36f));
                    e.Caja(Hueso.Pecho, 0.04f, 0.34f, 0.02f, V(0f, -0.04f, -0.12f), Tinta.Blanco, V(0f, 0f, -36f));
                    e.Cilindro(Hueso.Cadera, 0.125f, 0.04f, V(0f, 0.03f, 0f), Tinta.Blanco, default, 10);
                    e.Cilindro(Hueso.Cadera, 0.026f, 0.36f, V(-0.17f, -0.16f, -0.03f), Tinta.Negro, V(14f, 0f, -8f));
                    break;

                case "mando-05":   // bicicleta plegada a la espalda (una rueda sobre la otra) y bolsa de correo cruzada
                    Rueda(e, V(0f, 0.43f, -0.17f), 0.17f);
                    Rueda(e, V(0f, -0.2f, -0.19f), 0.17f);
                    e.Barra(Hueso.Pecho, V(0f, -0.2f, -0.19f), V(0f, 0.43f, -0.17f), 0.016f, Tinta.Celeste);
                    e.Barra(Hueso.Pecho, V(0f, -0.2f, -0.19f), V(0.11f, 0.12f, -0.17f), 0.016f, Tinta.Celeste);
                    e.Barra(Hueso.Pecho, V(0.11f, 0.12f, -0.17f), V(0f, 0.43f, -0.17f), 0.016f, Tinta.Celeste);
                    e.Barra(Hueso.Pecho, V(-0.14f, 0.2f, -0.18f), V(0.14f, 0.2f, -0.18f), 0.014f, Tinta.Metal);
                    e.Caja(Hueso.Cadera, 0.11f, 0.14f, 0.2f, V(-0.19f, -0.04f, 0.03f), Tinta.Cuero, default, 0.02f);
                    e.Barra(Hueso.Pecho, V(0.11f, 0.1f, 0.11f), V(-0.15f, -0.24f, 0.1f), 0.012f, Tinta.Cuero);
                    e.Esfera(Hueso.Cabeza, 0.085f, V(0f, 0.09f, -0.01f), Tinta.Celeste);
                    e.Prop(2);   // sobre en la mano
                    e.Caja(Hueso.ManoD, 0.02f, 0.11f, 0.08f, V(0f, -0.07f, 0.02f), Tinta.Blanco, default, 0.002f);
                    e.SinProp();
                    break;

                case "mando-06":   // gafas cerradas, mando con antenas en V y el cuadricoptero suspendido sobre la cabeza
                    e.Caja(Hueso.Cabeza, 0.15f, 0.06f, 0.07f, V(0f, 0.055f, 0.085f), Tinta.Negro, default, 0.012f);
                    e.Caja(Hueso.Pecho, 0.17f, 0.08f, 0.05f, V(0f, -0.2f, 0.19f), Tinta.GrisOscuro, default, 0.012f);
                    e.Barra(Hueso.Pecho, V(-0.06f, -0.17f, 0.2f), V(-0.17f, -0.02f, 0.24f), 0.008f, Tinta.Metal);
                    e.Barra(Hueso.Pecho, V(0.06f, -0.17f, 0.2f), V(0.17f, -0.02f, 0.24f), 0.008f, Tinta.Metal);
                    e.Caja(Hueso.Pecho, 0.2f, 0.16f, 0.1f, V(0f, -0.04f, -0.15f), Tinta.Verde);
                    e.Prop(1);   // dron guardado en el aire, sobre la cabeza
                    e.Caja(Hueso.Cabeza, 0.14f, 0.06f, 0.14f, V(0f, 0.48f, 0f), Tinta.GrisOscuro, default, 0.02f);
                    for (int i = 0; i < 4; i++)
                    {
                        var punta = V((i & 1) == 0 ? 0.2f : -0.2f, 0.5f, i < 2 ? 0.2f : -0.2f);
                        e.Barra(Hueso.Cabeza, V(0f, 0.48f, 0f), punta, 0.012f, Tinta.Metal);
                        e.Cilindro(Hueso.Cabeza, 0.11f, 0.012f, punta + V(0f, 0.025f, 0f), Tinta.Verde, default, 8);
                    }
                    e.Esfera(Hueso.Cabeza, 0.03f, V(0f, 0.43f, 0.06f), Tinta.Rojo, true);
                    e.SinProp();
                    break;
            }
        }

        public override void Porte(FichaDeSoldado f, float t, float metros, ref PoseSoldado p)
        {
            switch (f.Id)
            {
                case "mando-01": p.manoD.Poner(0.14f, 0.07f, 0.08f); p.manoI.Poner(-0.15f, -0.2f, 0.12f); p.cabezaX += -5f; break;
                case "mando-02": p.manoD.Poner(0.04f, 0.1f, 0.15f); p.manoI.Poner(-0.14f, -0.14f, 0.06f); p.mostrar |= 1u << 1; break;
                case "mando-03": p.manoD.Poner(0.01f, -0.07f, 0.17f); p.manoI.Poner(-0.01f, -0.2f, 0.17f); break;
                case "mando-04": p.manoD.Poner(0.19f, 0.12f, 0.08f); p.manoI.Poner(-0.15f, -0.27f, 0.02f); break;
                case "mando-05": p.manoD.Poner(0.02f, -0.03f, 0.14f); p.manoI.Poner(-0.08f, -0.15f, 0.12f); break;
                case "mando-06": p.manoD.Poner(0.06f, -0.18f, 0.17f); p.manoI.Poner(-0.06f, -0.18f, 0.17f); p.mostrar |= 1u << 1; break;
            }
        }

        public override float DuracionPropio(FichaDeSoldado f)
        {
            switch (f.Id)
            {
                case "mando-01": return 2.8f; case "mando-02": return 2.0f; case "mando-03": return 2.4f;
                case "mando-04": return 2.2f; case "mando-05": return 1.4f; default: return 3.4f;
            }
        }

        public override void Propio(FichaDeSoldado f, float t, ref PoseSoldado p)
        {
            float u = Mathf.Repeat(t / DuracionPropio(f), 1f);
            switch (f.Id)
            {
                case "mando-01":   // alza el sable, lo baja en corte hasta senalar al frente y sacude la capa
                {
                    float alza = T(u, 0f, 0.24f), corte = T(u, 0.32f, 0.47f), vuelve = T(u, 0.84f, 1f);
                    float sacude = T(u, 0.5f, 0.62f) - T(u, 0.66f, 0.8f);
                    var porte = V(0.14f, 0.07f, 0.08f);
                    var d = Vector3.Lerp(porte, V(0.13f, 0.37f, 0.03f), alza);
                    d = Vector3.Lerp(d, V(0.11f, 0.03f, 0.33f), corte);
                    d = Vector3.Lerp(d, porte, vuelve);
                    p.manoD.Poner(d.x, d.y, d.z);
                    var i = Vector3.Lerp(V(-0.15f, -0.2f, 0.12f), V(-0.27f, -0.06f, -0.2f), sacude);
                    p.manoI.Poner(i.x, i.y, i.z);
                    float paso = T(u, 0.28f, 0.46f) - vuelve;
                    p.pieD.Poner(0.09f, 0.05f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(paso)), 0.19f * paso);
                    p.pieI.Poner(-0.09f, 0f, -0.05f);
                    p.torsoX += -7f * (alza - corte) + 6f * (corte - vuelve);
                    p.torsoY += -20f * (corte - vuelve) + 14f * sacude;
                    p.cabezaX += -5f - 12f * (alza - vuelve);
                    break;
                }
                case "mando-02":   // cuatro flexiones gritando, el brazo marca compas y pisa alternado
                {
                    float dobla = PoseSoldado.Onda01(u, 4f), pisa = PoseSoldado.Onda(u, 2f);
                    p.mostrar |= 1u << 1;
                    p.torsoX += 24f * dobla;
                    p.manoD.Poner(0.04f, 0.1f, 0.15f);
                    p.manoI.Poner(-0.22f, -0.14f + 0.36f * dobla, 0.13f);
                    p.pieD.Poner(0.1f, 0.11f * Mathf.Max(0f, pisa), 0.02f);
                    p.pieI.Poner(-0.1f, 0.11f * Mathf.Max(0f, -pisa), 0.02f);
                    p.cabezaY += 24f * pisa; p.cabezaX += -10f * dobla;
                    break;
                }
                case "mando-03":   // gran ocho con la bandera, peso de pierna a pierna y la cabeza siguiendo el pano
                {
                    float s = PoseSoldado.Onda(u, 1f), o = PoseSoldado.Onda(u, 2f);
                    p.torsoZ += 27f * s; p.torsoX += 11f * o; p.torsoY += 17f * s;
                    p.lado = 0.08f * s;
                    p.manoD.Poner(0.01f + 0.05f * o, -0.07f + 0.09f * s, 0.17f);
                    p.manoI.Poner(-0.01f + 0.05f * o, -0.2f - 0.07f * s, 0.17f);
                    p.pieD.Poner(0.19f, 0f, 0f); p.pieI.Poner(-0.19f, 0f, 0f);
                    p.cabezaY += 28f * s; p.cabezaX += -18f - 8f * o;
                    break;
                }
                case "mando-04":   // brazo en cruz, paleta arriba, giro seco, indica el paso y golpe de tacon
                {
                    float cruz = T(u, 0f, 0.16f) - T(u, 0.86f, 1f);
                    float cabeza = T(u, 0.2f, 0.28f) - T(u, 0.68f, 0.77f);
                    float giro = T(u, 0.3f, 0.39f) - T(u, 0.74f, 0.86f);
                    float indica = T(u, 0.46f, 0.55f) - T(u, 0.72f, 0.84f);
                    float tacon = T(u, 0.56f, 0.63f) - T(u, 0.86f, 0.97f);
                    var d = Vector3.Lerp(V(0.19f, 0.12f, 0.08f), V(0.16f, 0.33f, 0.05f), cruz);
                    d = Vector3.Lerp(d, V(0.12f, 0.03f, 0.33f), indica);
                    p.manoD.Poner(d.x, d.y, d.z);
                    var i = Vector3.Lerp(V(-0.15f, -0.27f, 0.02f), V(-0.4f, 0.07f, 0.02f), cruz);
                    p.manoI.Poner(i.x, i.y, i.z);
                    p.torsoY += 72f * giro; p.cabezaY += 30f * cabeza;
                    p.pieD.Poner(0.11f, 0f, 0f);
                    p.pieI.Poner(-0.17f + 0.12f * tacon, 0.06f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(tacon)), 0f);
                    break;
                }
                case "mando-05":   // sprint en el lugar, frena en zancada, saca el sobre, reverencia, saluda y pivota
                {
                    float corre = T(u, 0f, 0.07f) - T(u, 0.28f, 0.36f), s = PoseSoldado.Onda(u, 4.5f);
                    float zancada = T(u, 0.33f, 0.46f) - T(u, 0.86f, 0.98f);
                    float bolsa = T(u, 0.4f, 0.52f) - T(u, 0.55f, 0.66f);
                    float entrega = T(u, 0.55f, 0.68f) - T(u, 0.72f, 0.8f);
                    float saludo = T(u, 0.72f, 0.82f) - T(u, 0.86f, 0.93f);
                    float pivote = T(u, 0.85f, 0.92f) - T(u, 0.92f, 1f);
                    var d = Vector3.Lerp(V(0.02f, -0.03f, 0.14f), V(0.14f, -0.08f + 0.14f * s, 0.14f), corre);
                    d = Vector3.Lerp(d, V(-0.13f, -0.23f, 0.08f), bolsa);
                    d = Vector3.Lerp(d, V(0.08f, -0.02f, 0.34f), entrega);
                    d = Vector3.Lerp(d, V(0.09f, 0.18f, 0.09f), saludo);
                    p.manoD.Poner(d.x, d.y, d.z);
                    var i = Vector3.Lerp(V(-0.08f, -0.15f, 0.12f), V(-0.14f, -0.08f - 0.14f * s, 0.1f), corre);
                    p.manoI.Poner(i.x, i.y, i.z);
                    var giro = Quaternion.Euler(0f, 55f * pivote, 0f);
                    var pd = giro * V(0.08f, 0.2f * corre * Mathf.Max(0f, s), 0.08f * corre * Mathf.Max(0f, s) + 0.19f * zancada);
                    var pi = giro * V(-0.08f, 0.2f * corre * Mathf.Max(0f, -s), 0.08f * corre * Mathf.Max(0f, -s) - 0.17f * zancada);
                    p.pieD.Poner(pd.x, pd.y, pd.z); p.pieI.Poner(pi.x, pi.y, pi.z);
                    p.giro = 55f * pivote;
                    p.caida = 0.09f * zancada;
                    p.torsoX += 10f * corre + 30f * entrega; p.cabezaX += 12f * bolsa - 8f * saludo;
                    if (u > 0.5f && u < 0.76f) p.mostrar |= 1u << 2;
                    break;
                }
                case "mando-06":   // sentado sobre los talones, pulgares en circulos, el cuerpo acompana el vuelo
                {
                    float vuelo = T(u, 0f, 0.18f) - 2f * T(u, 0.26f, 0.5f) + T(u, 0.56f, 0.68f);
                    float atras = T(u, 0.68f, 0.8f) - T(u, 0.88f, 1f);
                    float a = u * Mathf.PI * 2f * 7f, c = Mathf.Cos(a) * 0.018f, s = Mathf.Sin(a) * 0.018f;
                    p.caida = 0.28f;
                    p.pieD.Poner(0.1f, 0f, -0.07f); p.pieI.Poner(-0.1f, 0f, 0.05f);
                    p.manoD.Poner(0.06f + c, -0.17f + s, 0.18f); p.manoI.Poner(-0.06f - c, -0.17f + s, 0.18f);
                    p.torsoZ += 19f * vuelo; p.torsoY += 12f * vuelo; p.torsoX += 4f - 26f * atras;
                    p.cabezaY += 42f * vuelo; p.cabezaX += -30f - 12f * atras;
                    break;
                }
            }
        }

        public override void Atacar(FichaDeSoldado f, float t, ref PoseSoldado p)
        {
            float subir = PoseSoldado.Suave(t / Mathf.Max(0.1f, f.Aviso));
            float golpe = t > f.Aviso ? Mathf.Max(0f, PoseSoldado.Onda(t - f.Aviso, 5f)) * Mathf.Clamp01((DuracionAtaque(f) - t) * 4f) : 0f;
            Porte(f, t, 0f, ref p);
            switch (f.Id)
            {
                case "mando-01":   // pistola a brazo extendido, de perfil, sable al hombro
                    p.manoI.Poner(Mathf.Lerp(-0.15f, -0.04f, subir), Mathf.Lerp(-0.2f, 0.05f, subir) + 0.03f * golpe, Mathf.Lerp(0.12f, 0.32f, subir) - 0.03f * golpe);
                    p.torsoY += 22f * subir; p.cabezaY += -18f * subir;
                    break;
                case "mando-02":   // suelta el megafono y encara el fusil
                    // del megafono al fusil sin soltar el peso de las manos (nada salta al empezar)
                    p.manoD.Poner(Mathf.Lerp(0.04f, 0.09f, subir), Mathf.Lerp(0.1f, -0.02f, subir), Mathf.Lerp(0.15f, 0.13f, subir) - 0.03f * golpe);
                    p.manoI.Poner(Mathf.Lerp(-0.14f, 0.02f, subir), Mathf.Lerp(-0.14f, 0f, subir), Mathf.Lerp(0.06f, 0.27f, subir) - 0.03f * golpe);
                    p.torsoX += 8f * subir - 7f * golpe; p.torsoY += 18f * subir; p.cabezaY += -14f * subir;
                    if (subir > 0.5f) p.mostrar = 1u << 2;
                    break;
                case "mando-03":   // una mano en el asta, la otra tira
                    p.manoI.Poner(Mathf.Lerp(-0.01f, -0.2f, subir), Mathf.Lerp(-0.2f, 0.03f, subir) + 0.03f * golpe, Mathf.Lerp(0.17f, 0.29f, subir) - 0.03f * golpe);
                    p.cabezaY += -20f * subir;
                    break;
                case "mando-04":   // planta la paleta de frente: alto
                    p.manoD.Poner(Mathf.Lerp(0.19f, 0.1f, subir), Mathf.Lerp(0.12f, 0.14f, subir), Mathf.Lerp(0.08f, 0.21f, subir));
                    p.manoI.Poner(Mathf.Lerp(-0.15f, -0.22f, subir), Mathf.Lerp(-0.27f, -0.2f, subir), 0.04f);
                    p.pieD.Poner(0.13f, 0f, 0.13f * subir, subir); p.pieI.Poner(-0.13f, 0f, -0.07f * subir, subir);
                    p.torsoX += 5f * golpe;
                    break;
                case "mando-05":   // tira de perfil, listo para salir corriendo
                    p.torsoY += 24f * subir; p.cabezaY += -20f * subir; p.torsoX += 8f * subir - 6f * golpe;
                    p.pieD.Poner(0.1f, 0f, -0.13f * subir, subir); p.pieI.Poner(-0.1f, 0f, 0.13f * subir, subir);
                    p.manoI.Poner(Mathf.Lerp(-0.08f, -0.18f, subir), Mathf.Lerp(-0.15f, -0.24f, subir), Mathf.Lerp(0.12f, -0.02f, subir));
                    p.manoD.Poner(Mathf.Lerp(0.02f, 0.09f, subir), Mathf.Lerp(-0.03f, 0.04f, subir) + 0.03f * golpe, Mathf.Lerp(0.14f, 0.32f, subir) - 0.03f * golpe);
                    break;
                case "mando-06":   // sin arma: se agacha y aprieta el disparador de la carga
                    p.caida = 0.28f * subir;
                    p.pieD.Poner(0.1f, 0f, -0.07f, subir); p.pieI.Poner(-0.1f, 0f, 0.05f, subir);
                    p.manoD.Poner(0.06f, -0.18f + 0.04f * golpe, 0.17f); p.cabezaX += -28f * subir;
                    p.mostrar = 0u;
                    break;
            }
        }
    }
}
