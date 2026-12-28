using UnityEngine;
using SP.Vida;

namespace SP.Vida.Tropa
{
    // Terreno: cada tipo se reconoce por lo que usa para moverse (esquies, escalera, palmas, camello, camara, caballo).
    [FamiliaVida("terreno", "soldados")]
    public sealed class FamiliaTerreno : FamiliaDeVista
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public override void Equipar(FichaDeSoldado f, Equipo e)
        {
            e.OcultaArmaDelJuego = true;
            switch (f.Id)
            {
                case "terreno-01":   // esquies largos, bastones con aro, gorro con pompon y antiparras
                    for (int s = -1; s <= 1; s += 2)
                    {
                        var pie = s > 0 ? Hueso.PieD : Hueso.PieI;
                        e.Caja(pie, 0.055f, 0.012f, 0.96f, V(0f, -0.038f, 0.1f), Tinta.Rojo);
                        e.Caja(pie, 0.055f, 0.012f, 0.09f, V(0f, -0.015f, 0.61f), Tinta.Rojo, V(-30f, 0f, 0f));
                        var mano = s > 0 ? Hueso.ManoD : Hueso.ManoI;
                        e.Barra(mano, V(0f, 0.03f, 0.02f), V(s * 0.07f, -0.36f, -0.4f), 0.009f, Tinta.Metal);
                        e.Cilindro(mano, 0.045f, 0.008f, V(s * 0.062f, -0.315f, -0.35f), Tinta.Negro, V(-47f, 0f, 0f));
                    }
                    e.Cono(Hueso.Cabeza, 0.095f, 0.03f, 0.12f, V(0f, 0.13f, -0.01f), Tinta.Azul);
                    e.Esfera(Hueso.Cabeza, 0.04f, V(0f, 0.21f, -0.02f), Tinta.Blanco);
                    e.Caja(Hueso.Cabeza, 0.15f, 0.045f, 0.03f, V(0f, 0.05f, 0.09f), Tinta.Naranja);
                    break;

                case "terreno-02":   // escalera a la espalda, rollos de cuerda en la cadera y gancho de tres puntas
                    for (int s = -1; s <= 1; s += 2)
                    {
                        e.Barra(Hueso.Pecho, V(s * 0.09f, -0.45f, -0.14f), V(s * 0.09f, 0.62f, -0.17f), 0.016f, Tinta.Madera);
                        e.Torno(Hueso.Cadera, 10, V(s * 0.17f, -0.05f, 0f), Tinta.Caqui, V(0f, 0f, 90f),
                            new Vector2(0.075f, -0.025f), new Vector2(0.12f, -0.025f), new Vector2(0.12f, 0.025f), new Vector2(0.075f, 0.025f), new Vector2(0.075f, -0.025f));
                    }
                    for (int i = 0; i < 6; i++) e.Caja(Hueso.Pecho, 0.19f, 0.022f, 0.022f, V(0f, -0.36f + i * 0.18f, -0.145f - i * 0.005f), Tinta.Madera);
                    e.Barra(Hueso.ManoD, V(0f, 0.04f, 0.02f), V(0f, -0.13f, 0.03f), 0.012f, Tinta.Metal);
                    e.Barra(Hueso.ManoD, V(0f, -0.13f, 0.03f), V(-0.08f, -0.08f, 0.03f), 0.012f, Tinta.Metal);
                    e.Barra(Hueso.ManoD, V(0f, -0.13f, 0.03f), V(0.08f, -0.08f, 0.03f), 0.012f, Tinta.Metal);
                    e.Barra(Hueso.ManoD, V(0f, -0.13f, 0.03f), V(0f, -0.08f, 0.11f), 0.012f, Tinta.Metal);
                    e.Esfera(Hueso.Cabeza, 0.1f, V(0f, 0.08f, -0.01f), Tinta.Naranja);
                    break;

                case "terreno-03":   // vincha, abanico de hojas de palma a la espalda y machete largo
                    for (int i = -3; i <= 3; i++)
                    {
                        float ang = i * 25f * Mathf.Deg2Rad;
                        var punta = V(Mathf.Sin(ang) * 0.42f, 0.02f + Mathf.Cos(ang) * 0.34f, -0.19f - Mathf.Abs(i) * 0.008f);
                        var medio = Vector3.Lerp(V(0f, 0.02f, -0.14f), punta, 0.65f);
                        e.Barra(Hueso.Pecho, V(0f, 0.02f, -0.14f), punta, 0.01f, Tinta.Marron);
                        e.Caja(Hueso.Pecho, 0.075f, 0.24f, 0.012f, medio, i % 2 == 0 ? Tinta.Verde : Tinta.Oliva, V(0f, 0f, -i * 25f));
                    }
                    e.Caja(Hueso.Cadera, 0.11f, 0.16f, 0.08f, V(-0.15f, -0.04f, -0.02f), Tinta.Cuero);
                    e.Cilindro(Hueso.Cabeza, 0.092f, 0.025f, V(0f, 0.075f, 0f), Tinta.Rojo);
                    e.Caja(Hueso.ManoD, 0.03f, 0.035f, 0.1f, V(0f, 0f, 0.01f), Tinta.Madera);
                    e.Caja(Hueso.ManoD, 0.012f, 0.065f, 0.38f, V(0f, 0.01f, 0.25f), Tinta.Metal);
                    e.Caja(Hueso.ManoD, 0.012f, 0.09f, 0.1f, V(0f, 0.022f, 0.43f), Tinta.Metal);
                    break;

                case "terreno-04":   // turbante con velo, fusil largo y el camello parado al lado (prop 1)
                    e.Torno(Hueso.Cabeza, 10, V(0f, 0.09f, 0f), Tinta.Blanco, Vector3.zero,
                        new Vector2(0.095f, -0.03f), new Vector2(0.125f, 0.02f), new Vector2(0.09f, 0.07f), new Vector2(0f, 0.085f));
                    e.Caja(Hueso.Cabeza, 0.14f, 0.2f, 0.015f, V(0f, -0.04f, -0.11f), Tinta.Blanco, V(12f, 0f, 0f));
                    e.Caja(Hueso.ManoD, 0.03f, 0.06f, 0.2f, V(0f, -0.02f, -0.02f), Tinta.Madera);
                    e.Cilindro(Hueso.ManoD, 0.014f, 0.62f, V(0f, -0.01f, 0.38f), Tinta.GrisOscuro, V(90f, 0f, 0f));
                    e.Cilindro(Hueso.Cadera, 0.05f, 0.11f, V(0.16f, -0.05f, -0.03f), Tinta.Cuero);
                    e.Prop(1);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        e.Barra(Hueso.Piso, V(-0.6f + s * 0.1f, 0.62f, 0.26f), V(-0.6f + s * 0.11f, 0f, 0.28f), 0.032f, Tinta.Desierto);
                        e.Barra(Hueso.Piso, V(-0.6f + s * 0.1f, 0.62f, -0.3f), V(-0.6f + s * 0.11f, 0f, -0.33f), 0.032f, Tinta.Desierto);
                        e.Caja(Hueso.Piso, 0.07f, 0.24f, 0.3f, V(-0.6f + s * 0.19f, 0.66f, -0.04f), Tinta.Cuero);
                    }
                    e.Caja(Hueso.Piso, 0.3f, 0.32f, 0.74f, V(-0.6f, 0.74f, -0.02f), Tinta.Desierto, default, 0.1f);
                    e.Cono(Hueso.Piso, 0.2f, 0.05f, 0.24f, V(-0.6f, 1.0f, -0.05f), Tinta.Desierto);
                    e.Caja(Hueso.Piso, 0.32f, 0.03f, 0.34f, V(-0.6f, 0.91f, -0.04f), Tinta.Rojo);
                    e.Barra(Hueso.Piso, V(-0.6f, 0.76f, 0.3f), V(-0.6f, 1.2f, 0.56f), 0.062f, Tinta.Desierto);
                    e.Caja(Hueso.Piso, 0.13f, 0.12f, 0.26f, V(-0.6f, 1.23f, 0.65f), Tinta.Desierto, default, 0.04f);
                    e.Barra(Hueso.Piso, V(-0.6f, 0.82f, -0.4f), V(-0.6f, 0.5f, -0.48f), 0.014f, Tinta.Marron);
                    e.Barra(Hueso.Piso, V(-0.17f, 0.55f, 0.1f), V(-0.55f, 1.18f, 0.68f), 0.006f, Tinta.Negro);   // rienda
                    e.SinProp();
                    break;

                case "terreno-05":   // camara inflada a la cintura, tubo respirador, antiparras y carabina en su bolsa
                    e.Torno(Hueso.Cadera, 14, V(0f, 0.05f, 0f), Tinta.Goma, Vector3.zero,
                        new Vector2(0.15f, -0.04f), new Vector2(0.23f, -0.085f), new Vector2(0.3f, -0.04f), new Vector2(0.3f, 0.04f),
                        new Vector2(0.23f, 0.085f), new Vector2(0.15f, 0.04f), new Vector2(0.15f, -0.04f));
                    e.Caja(Hueso.Cadera, 0.09f, 0.1f, 0.04f, V(0f, 0.05f, 0.295f), Tinta.Naranja);
                    e.Barra(Hueso.Cabeza, V(0.1f, 0f, 0.07f), V(0.115f, 0.24f, -0.02f), 0.016f, Tinta.Naranja);
                    e.Caja(Hueso.Cabeza, 0.16f, 0.05f, 0.035f, V(0f, 0.055f, 0.092f), Tinta.Celeste);
                    e.Caja(Hueso.ManoD, 0.46f, 0.085f, 0.07f, V(-0.13f, 0.02f, 0.02f), Tinta.OlivaOscuro, default, 0.02f);
                    e.Cilindro(Hueso.ManoD, 0.014f, 0.14f, V(-0.41f, 0.025f, 0.02f), Tinta.Negro, V(0f, 0f, 90f));
                    break;

                default:   // jinete: sombrero, sable curvo, banderola y el caballo (prop 1; patas en 2 y 3)
                    e.Cilindro(Hueso.Cabeza, 0.15f, 0.012f, V(0f, 0.095f, 0f), Tinta.Marron);
                    e.Cono(Hueso.Cabeza, 0.09f, 0.07f, 0.075f, V(0f, 0.135f, 0f), Tinta.Marron);
                    e.Cilindro(Hueso.ManoD, 0.016f, 0.09f, V(0f, 0f, 0f), Tinta.Laton, V(90f, 0f, 0f));
                    e.Caja(Hueso.ManoD, 0.012f, 0.04f, 0.26f, V(0f, 0.02f, 0.17f), Tinta.Metal, V(-6f, 0f, 0f));
                    e.Caja(Hueso.ManoD, 0.012f, 0.035f, 0.22f, V(0f, 0.065f, 0.39f), Tinta.Metal, V(-20f, 0f, 0f));
                    e.Barra(Hueso.Cadera, V(-0.1f, -0.05f, -0.2f), V(-0.14f, 0.72f, -0.34f), 0.009f, Tinta.Madera);
                    e.Caja(Hueso.Cadera, 0.012f, 0.12f, 0.22f, V(-0.14f, 0.65f, -0.45f), Tinta.Rojo);
                    e.Prop(1);
                    e.Caja(Hueso.Piso, 0.25f, 0.3f, 0.8f, V(0f, 0.52f, -0.02f), Tinta.Marron, default, 0.11f);
                    e.Caja(Hueso.Piso, 0.27f, 0.035f, 0.32f, V(0f, 0.68f, 0f), Tinta.Rojo);
                    e.Barra(Hueso.Piso, V(0f, 0.55f, 0.32f), V(0f, 0.9f, 0.55f), 0.075f, Tinta.Marron);
                    e.Caja(Hueso.Piso, 0.11f, 0.12f, 0.27f, V(0f, 0.9f, 0.66f), Tinta.Marron, V(28f, 0f, 0f), 0.04f);
                    e.Barra(Hueso.Piso, V(0f, 0.94f, 0.5f), V(0f, 0.68f, 0.3f), 0.025f, Tinta.Negro);
                    e.Barra(Hueso.Piso, V(0f, 0.62f, -0.4f), V(0f, 0.22f, -0.56f), 0.035f, Tinta.Negro);
                    e.SinProp();
                    for (int paso = 0; paso < 2; paso++)
                    {
                        e.Prop(2 + paso);
                        for (int s = -1; s <= 1; s += 2)
                        {
                            float abre = (paso == 0 ? 0.02f : 0.14f) * s;
                            e.Barra(Hueso.Piso, V(s * 0.09f, 0.45f, 0.27f), V(s * 0.09f, paso == 1 && s > 0 ? 0.08f : 0f, 0.29f + abre), 0.032f, Tinta.Marron);
                            e.Barra(Hueso.Piso, V(s * 0.09f, 0.45f, -0.33f), V(s * 0.09f, paso == 1 && s < 0 ? 0.08f : 0f, -0.35f - abre), 0.032f, Tinta.Marron);
                        }
                        e.SinProp();
                    }
                    break;
            }
        }

        // Montado: la cadera sube hasta la silla, los pies abrazan el caballo y las patas cambian con lo andado.
        static void Montado(ref PoseSoldado p, int patas)
        {
            p.mostrar |= (1u << 1) | (1u << patas);
            p.caida = -0.32f;
            p.pieD.Poner(0.17f, 0.3f, 0.09f); p.pieI.Poner(-0.17f, 0.3f, 0.09f);
        }

        public override void Porte(FichaDeSoldado f, float t, float metros, ref PoseSoldado p)
        {
            switch (f.Id)
            {
                case "terreno-01": p.manoD.Poner(0.17f, -0.24f, -0.02f); p.manoI.Poner(-0.17f, -0.24f, -0.02f); p.torsoX += 6f; break;
                case "terreno-02": p.manoD.Poner(0.17f, -0.2f, 0.11f + 0.03f * PoseSoldado.Onda(t, 0.7f)); p.manoI.Poner(-0.14f, -0.22f, 0.04f); break;
                case "terreno-03": p.manoD.Poner(0.14f, -0.24f, 0.11f); p.manoI.Poner(-0.06f, -0.02f, 0.24f); p.torsoX += 4f; break;
                case "terreno-04": p.manoD.Poner(0.15f, -0.22f, 0.07f); p.manoI.Poner(-0.17f, -0.06f, 0.14f); p.mostrar |= 1u << 1; break;
                case "terreno-05": p.manoD.Poner(0.14f, 0.33f, 0.05f); p.manoI.Poner(-0.14f, 0.33f, 0.05f); break;
                default:
                    Montado(ref p, Mathf.Repeat(metros, 1.4f) < 0.7f ? 2 : 3);
                    p.manoI.Poner(-0.05f, -0.14f, 0.19f); p.manoD.Poner(0.15f, -0.02f, 0.07f);
                    break;
            }
        }

        public override float DuracionPropio(FichaDeSoldado f)
        {
            switch (f.Id)
            {
                case "terreno-01": return 1.8f; case "terreno-02": return 2.6f; case "terreno-03": return 1.6f;
                case "terreno-04": return 3.8f; case "terreno-05": return 3.0f; default: return 1.2f;
            }
        }

        public override void Propio(FichaDeSoldado f, float t, ref PoseSoldado p)
        {
            float u = Mathf.Repeat(t / DuracionPropio(f), 1f);
            switch (f.Id)
            {
                case "terreno-01":   // empuje doble de bastones y posicion de huevo, sin despegar los pies
                {
                    float empuja = PoseSoldado.Tramo(u, 0.05f, 0.35f) - PoseSoldado.Tramo(u, 0.7f, 1f);
                    var m = Vector3.Lerp(new Vector3(0.13f, 0.16f, 0.27f), new Vector3(0.17f, -0.27f, -0.2f), empuja);
                    p.manoD.Poner(m.x, m.y, m.z); p.manoI.Poner(-m.x, m.y, m.z);
                    p.caida = 0.03f + 0.17f * empuja;
                    p.pieD.Poner(0.09f, 0f, 0f); p.pieI.Poner(-0.09f, 0f, 0f);
                    p.torsoX += 8f + 45f * empuja; p.cabezaX += 14f * empuja;
                    break;
                }
                case "terreno-02":   // revolea el gancho tres veces, lo tira arriba y trepa mano sobre mano
                {
                    float trepa = PoseSoldado.Tramo(u, 0.48f, 0.56f) - PoseSoldado.Tramo(u, 0.92f, 1f);
                    float tira = PoseSoldado.Tramo(u, 0.4f, 0.48f) - PoseSoldado.Tramo(u, 0.52f, 0.6f);
                    float giro = Mathf.Clamp01(u / 0.4f) * Mathf.PI * 6f;
                    var d = new Vector3(0.23f, -0.02f + 0.17f * Mathf.Sin(giro), 0.08f + 0.17f * Mathf.Cos(giro));
                    var i = new Vector3(-0.1f, -0.14f, 0.12f);
                    float alterna = PoseSoldado.Onda(u, 7f);
                    d = Vector3.Lerp(d, new Vector3(0.12f, 0.38f, 0.16f), tira);
                    d = Vector3.Lerp(d, new Vector3(0.07f, 0.2f + 0.15f * alterna, 0.19f), trepa);
                    i = Vector3.Lerp(i, new Vector3(-0.07f, 0.2f - 0.15f * alterna, 0.19f), trepa);
                    p.manoD.Poner(d.x, d.y, d.z); p.manoI.Poner(i.x, i.y, i.z);
                    p.pieD.Poner(0.1f, (0.11f + 0.09f * alterna) * trepa, 0.17f * trepa);
                    p.pieI.Poner(-0.1f, (0.11f - 0.09f * alterna) * trepa, 0.17f * trepa);
                    p.caida = 0.07f * trepa;
                    p.cabezaX += -30f * Mathf.Max(tira, trepa); p.torsoX += -8f * trepa + 12f * tira; p.torsoY += 14f * (1f - trepa) * PoseSoldado.Onda(u, 7.5f);
                    break;
                }
                case "terreno-03":   // dos tajos en X, cada uno con un paso hacia su lado
                {
                    bool segundo = u >= 0.5f;
                    float v = segundo ? (u - 0.5f) * 2f : u * 2f;
                    float alza = PoseSoldado.Tramo(v, 0f, 0.4f), baja = PoseSoldado.Tramo(v, 0.45f, 0.72f), vuelve = PoseSoldado.Tramo(v, 0.75f, 1f);
                    float lado = segundo ? -1f : 1f;
                    var guardia = new Vector3(0.14f, -0.1f, 0.18f);
                    var arriba = new Vector3(0.24f * lado, 0.26f, 0.08f);
                    var abajo = new Vector3(-0.18f * lado, -0.22f, 0.2f);
                    var d = Vector3.Lerp(Vector3.Lerp(Vector3.Lerp(guardia, arriba, alza), abajo, baja), guardia, vuelve);
                    p.manoD.Poner(d.x, d.y, d.z);
                    float aparta = alza - vuelve;
                    p.manoI.Poner(-0.08f - 0.08f * aparta, -0.08f + 0.2f * aparta, 0.2f);
                    float avanza = baja - vuelve, alzado = 0.06f * Mathf.Sin(Mathf.Clamp01((v - 0.4f) / 0.35f) * Mathf.PI);
                    if (segundo) { p.pieI.Poner(-0.1f - 0.05f * avanza, alzado, 0.19f * avanza); p.pieD.Poner(0.09f, 0f, -0.04f); }
                    else { p.pieD.Poner(0.1f + 0.05f * avanza, alzado, 0.19f * avanza); p.pieI.Poner(-0.09f, 0f, -0.04f); }
                    p.torsoY += 40f * lado * (alza - baja * 1.9f + vuelve * 0.9f);
                    p.torsoX += 20f * avanza; p.caida = 0.07f * avanza; p.lado = 0.05f * lado * avanza;
                    break;
                }
                case "terreno-04":   // tira de las riendas dos veces, palmea, se arrodilla detras y bebe de la bota
                {
                    float baja = PoseSoldado.Tramo(u, 0.4f, 0.52f) - PoseSoldado.Tramo(u, 0.9f, 1f);
                    float jala = u < 0.32f ? PoseSoldado.Onda01(u / 0.32f, 2f) : 0f;
                    float palmea = u > 0.32f && u < 0.42f ? PoseSoldado.Onda01((u - 0.32f) / 0.1f, 2f) : 0f;
                    float bebe = PoseSoldado.Tramo(u, 0.6f, 0.68f) - PoseSoldado.Tramo(u, 0.8f, 0.88f);
                    var i = Vector3.Lerp(new Vector3(-0.17f, 0.04f, 0.18f), new Vector3(-0.18f, -0.24f, 0.14f), jala);
                    i = Vector3.Lerp(i, new Vector3(-0.3f, -0.04f - 0.1f * palmea, 0.14f), PoseSoldado.Tramo(u, 0.28f, 0.34f) - PoseSoldado.Tramo(u, 0.42f, 0.5f));
                    i = Vector3.Lerp(i, new Vector3(-0.04f, 0.13f, 0.11f), bebe);
                    p.manoI.Poner(i.x, i.y, i.z);
                    var d = Vector3.Lerp(new Vector3(0.15f, -0.22f, 0.07f), new Vector3(0.08f, -0.02f, 0.2f), baja);
                    p.manoD.Poner(d.x, d.y, d.z);
                    p.caida = 0.08f * jala + 0.22f * baja;
                    p.pieD.Poner(0.09f, 0f, -0.2f * baja); p.pieI.Poner(-0.1f, 0f, 0.13f * baja);
                    p.torsoX += 24f * jala + 10f * baja - 24f * bebe; p.cabezaX += 18f * palmea - 38f * bebe; p.cabezaY += -30f * (palmea > 0f ? 1f : 0f) * palmea;
                    break;
                }
                case "terreno-05":   // brazada de rana: manos del pecho hacia afuera en circulo, rodillas recogen y patean
                {
                    float a = u * Mathf.PI * 4f;
                    float abre = 0.5f - 0.5f * Mathf.Cos(a);
                    float patea = 0.5f - 0.5f * Mathf.Cos(a - 1.2f);
                    var m = new Vector3(0.05f + 0.34f * abre, 0.0f, 0.13f + 0.17f * Mathf.Max(0f, Mathf.Sin(a)));
                    p.manoD.Poner(m.x, m.y, m.z); p.manoI.Poner(-m.x, m.y, m.z);
                    float recoge = Mathf.Max(0f, Mathf.Sin(a - 0.6f));
                    p.pieD.Poner(0.07f + 0.19f * patea, 0.19f * recoge, -0.08f * recoge);
                    p.pieI.Poner(-0.07f - 0.19f * patea, 0.19f * recoge, -0.08f * recoge);
                    p.caida = 0.06f + 0.06f * Mathf.Sin(a);
                    p.torsoX += 14f - 10f * abre; p.cabezaX += -10f + 6f * abre;
                    break;
                }
                default:   // galope: el asiento sube y baja tres veces y el sable da la vuelta entera por la derecha
                {
                    Galope(ref p, u);
                    break;
                }
            }
        }

        static void Galope(ref PoseSoldado p, float u)
        {
            Montado(ref p, Mathf.Repeat(u * 3f, 1f) < 0.5f ? 2 : 3);
            float bote = PoseSoldado.Onda01(u, 3f), a = u * Mathf.PI * 2f;
            p.caida -= 0.06f * bote;
            p.manoD.Poner(0.27f, 0.02f + 0.27f * Mathf.Cos(a), 0.05f + 0.27f * Mathf.Sin(a));
            p.manoI.Poner(-0.05f, -0.15f + 0.04f * bote, 0.2f);
            p.torsoX += 22f + 8f * bote; p.torsoY += 16f * Mathf.Sin(a); p.cabezaX += -10f; p.cabezaY += 14f * Mathf.Sin(a);
        }

        public override float DuracionAtaque(FichaDeSoldado f)
        {
            switch (f.Id)
            {
                case "terreno-03": return 1.0f;
                case "terreno-06": return 1.2f;
                default: return f.Aviso + 0.6f;
            }
        }

        public override void Atacar(FichaDeSoldado f, float t, ref PoseSoldado p)
        {
            float subir = PoseSoldado.Suave(t / Mathf.Max(0.1f, f.Aviso));
            float golpe = t > f.Aviso ? Mathf.Max(0f, PoseSoldado.Onda(t - f.Aviso, 5f)) * Mathf.Clamp01((DuracionAtaque(f) - t) * 4f) : 0f;
            switch (f.Id)
            {
                case "terreno-01":   // agachado sobre los esquies, el subfusil sale hacia el costado izquierdo
                    p.caida = 0.14f; p.pieD.Poner(0.09f, 0f, 0.06f); p.pieI.Poner(-0.09f, 0f, -0.04f);
                    p.torsoX += 24f; p.torsoY += -40f; p.cabezaY += -18f;
                    p.manoD.Poner(0.02f, -0.02f, 0.24f - 0.03f * golpe); p.manoI.Poner(-0.12f, -0.05f, 0.27f - 0.03f * golpe);
                    break;
                case "terreno-03":   // tajo cruzado: el brazo sube y cae (el golpe sale a los 'aviso' segundos)
                {
                    float alza = PoseSoldado.Tramo(t, 0f, 0.25f), baja = PoseSoldado.Tramo(t, 0.28f, 0.48f), vuelve = PoseSoldado.Tramo(t, 0.7f, 1f);
                    var guardia = new Vector3(0.14f, -0.12f, 0.16f);
                    var d = Vector3.Lerp(Vector3.Lerp(Vector3.Lerp(guardia, new Vector3(0.24f, 0.26f, 0.08f), alza), new Vector3(-0.18f, -0.2f, 0.22f), baja), guardia, vuelve);
                    p.manoD.Poner(d.x, d.y, d.z); p.manoI.Poner(-0.12f, -0.02f, 0.2f);
                    p.torsoY += 35f * (alza - 2f * baja + vuelve); p.torsoX += 18f * (baja - vuelve);
                    p.pieD.Poner(0.1f, 0f, 0.14f * (baja - vuelve)); p.pieI.Poner(-0.09f, 0f, -0.05f);
                    break;
                }
                case "terreno-04":   // rodilla en tierra, fusil apoyado a la altura del lomo
                    p.caida = 0.14f * subir; p.pieD.Poner(0.09f, 0f, -0.16f * subir); p.pieI.Poner(-0.1f, 0f, 0.13f * subir);
                    Encarar(ref p, subir, golpe);
                    p.manoD.pos.y += 0.05f; p.manoI.pos.y += 0.05f;
                    break;
                case "terreno-06": Galope(ref p, Mathf.Repeat(t / 1.2f, 1f)); break;
                default: base.Atacar(f, t, ref p); break;
            }
        }
    }
}
