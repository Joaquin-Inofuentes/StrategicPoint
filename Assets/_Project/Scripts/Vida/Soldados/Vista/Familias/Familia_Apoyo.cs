using UnityEngine;
using SP.Vida;

namespace SP.Vida.Tropa
{
    // Apoyo de fuego: armas grandes. Cada tipo se reconoce por lo que carga.
    [FamiliaVida("apoyo", "soldados")]
    public sealed class FamiliaApoyo : FamiliaDeVista
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public override void Equipar(FichaDeSoldado f, Equipo e)
        {
            e.OcultaArmaDelJuego = true;
            switch (f.Id)
            {
                case "apoyo-01":   // tripode plegado en la espalda (patas largas), tambor de cinta y ametralladora larga
                    e.Barra(Hueso.Pecho, V(0f, 0.02f, -0.12f), V(-0.2f, 0.3f, -0.2f), 0.018f, Tinta.GrisOscuro);
                    e.Barra(Hueso.Pecho, V(0f, 0.02f, -0.12f), V(0.2f, 0.3f, -0.2f), 0.018f, Tinta.GrisOscuro);
                    e.Barra(Hueso.Pecho, V(0f, 0.02f, -0.12f), V(0f, -0.36f, -0.24f), 0.018f, Tinta.GrisOscuro);
                    e.Cilindro(Hueso.Pecho, 0.06f, 0.07f, V(0f, 0.0f, -0.14f), Tinta.Metal, V(90f, 0f, 0f));
                    e.Cilindro(Hueso.Cadera, 0.085f, 0.09f, V(-0.16f, 0f, 0.02f), Tinta.OlivaOscuro, V(0f, 0f, 90f));
                    e.Caja(Hueso.ManoD, 0.07f, 0.085f, 0.26f, V(0f, 0.01f, 0.06f), Tinta.Negro);
                    e.Cilindro(Hueso.ManoD, 0.022f, 0.34f, V(0f, 0.02f, 0.36f), Tinta.Metal, V(90f, 0f, 0f));
                    e.Cilindro(Hueso.ManoD, 0.034f, 0.07f, V(0f, 0.02f, 0.52f), Tinta.GrisOscuro, V(90f, 0f, 0f));
                    e.Caja(Hueso.Cabeza, 0.17f, 0.045f, 0.19f, V(0f, 0.1f, 0f), Tinta.Oliva);
                    // tripode desplegado en el piso (prop 1)
                    e.Prop(1);
                    e.Barra(Hueso.Piso, V(0f, 0.3f, 0.42f), V(-0.2f, 0f, 0.3f), 0.016f, Tinta.Metal);
                    e.Barra(Hueso.Piso, V(0f, 0.3f, 0.42f), V(0.2f, 0f, 0.3f), 0.016f, Tinta.Metal);
                    e.Barra(Hueso.Piso, V(0f, 0.3f, 0.42f), V(0f, 0f, 0.66f), 0.016f, Tinta.Metal);
                    e.Caja(Hueso.Piso, 0.07f, 0.08f, 0.2f, V(0f, 0.33f, 0.45f), Tinta.Negro);
                    e.Cilindro(Hueso.Piso, 0.02f, 0.3f, V(0f, 0.34f, 0.68f), Tinta.Metal, V(90f, 0f, 0f));
                    e.Caja(Hueso.Piso, 0.1f, 0.07f, 0.1f, V(-0.11f, 0.29f, 0.42f), Tinta.OlivaOscuro);
                    e.SinProp();
                    break;

                case "apoyo-02":   // tubo grueso en diagonal y placa base redonda a la espalda, granadas al pecho
                    e.Cilindro(Hueso.Pecho, 0.065f, 0.62f, V(0.02f, 0.08f, -0.19f), Tinta.OlivaOscuro, V(0f, 0f, 38f));
                    e.Cilindro(Hueso.Pecho, 0.075f, 0.05f, V(-0.17f, 0.33f, -0.19f), Tinta.GrisOscuro, V(0f, 0f, 38f));
                    e.Cilindro(Hueso.Cadera, 0.17f, 0.04f, V(0f, 0.04f, -0.14f), Tinta.Metal, V(90f, 0f, 0f), 10);
                    for (int i = -1; i <= 1; i++) e.Cilindro(Hueso.Pecho, 0.024f, 0.09f, V(i * 0.065f, -0.07f, 0.12f), Tinta.Laton);
                    e.Cono(Hueso.Cabeza, 0.14f, 0.08f, 0.06f, V(0f, 0.11f, 0f), Tinta.Oliva);
                    e.Prop(1);   // tubo emplazado
                    e.Cilindro(Hueso.Piso, 0.045f, 0.4f, V(0.14f, 0.17f, 0.28f), Tinta.GrisOscuro, V(32f, 0f, 0f));
                    e.Cilindro(Hueso.Piso, 0.11f, 0.03f, V(0.14f, 0.015f, 0.2f), Tinta.Metal);
                    e.Barra(Hueso.Piso, V(0.14f, 0.24f, 0.33f), V(0.02f, 0f, 0.42f), 0.012f, Tinta.Metal);
                    e.Barra(Hueso.Piso, V(0.14f, 0.24f, 0.33f), V(0.26f, 0f, 0.42f), 0.012f, Tinta.Metal);
                    e.SinProp();
                    e.Prop(2);   // granada en la mano
                    e.Cilindro(Hueso.ManoI, 0.025f, 0.11f, V(0f, 0f, 0.02f), Tinta.Laton);
                    e.SinProp();
                    break;

                case "apoyo-03":   // tubo gordo al hombro con dos cohetes de repuesto parados a la espalda
                    e.Cilindro(Hueso.Pecho, 0.075f, 0.72f, V(0.15f, 0.2f, 0.05f), Tinta.Oliva, V(90f, 0f, 0f), 10);
                    e.Cono(Hueso.Pecho, 0.075f, 0.115f, 0.09f, V(0.15f, 0.2f, -0.35f), Tinta.GrisOscuro, V(-90f, 0f, 0f), 10);
                    e.Cono(Hueso.Pecho, 0.085f, 0f, 0.14f, V(0.15f, 0.2f, 0.48f), Tinta.Rojo, V(90f, 0f, 0f), 10);
                    e.Caja(Hueso.Pecho, 0.05f, 0.08f, 0.09f, V(0.07f, 0.27f, 0.12f), Tinta.Negro);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        e.Cilindro(Hueso.Pecho, 0.035f, 0.3f, V(s * 0.09f, 0.16f, -0.17f), Tinta.GrisOscuro, V(0f, 0f, s * -8f));
                        e.Cono(Hueso.Pecho, 0.052f, 0f, 0.12f, V(s * 0.12f, 0.37f, -0.17f), Tinta.Rojo, V(0f, 0f, s * -8f));
                    }
                    e.Caja(Hueso.Cabeza, 0.16f, 0.07f, 0.17f, V(0f, 0.09f, -0.01f), Tinta.Caqui, default, 0.03f);
                    break;

                case "apoyo-04":   // tambor grande delante, bandolera de granadas cruzada y hombreras
                    e.Cilindro(Hueso.ManoD, 0.095f, 0.13f, V(0f, -0.01f, 0.13f), Tinta.GrisOscuro, V(90f, 0f, 0f), 6);
                    e.Cilindro(Hueso.ManoD, 0.04f, 0.2f, V(0f, 0.02f, 0.29f), Tinta.Metal, V(90f, 0f, 0f));
                    e.Caja(Hueso.ManoD, 0.05f, 0.09f, 0.14f, V(0f, 0f, -0.01f), Tinta.Negro);
                    for (int i = 0; i < 6; i++) e.Cilindro(Hueso.Pecho, 0.027f, 0.06f, V(-0.13f + i * 0.052f, 0.09f - i * 0.045f, 0.125f), Tinta.Verde, V(0f, 0f, 40f));
                    e.Cilindro(Hueso.BrazoD, 0.075f, 0.09f, V(0.02f, -0.01f, 0f), Tinta.Caqui, V(0f, 0f, 90f));
                    e.Cilindro(Hueso.BrazoI, 0.075f, 0.09f, V(-0.02f, -0.01f, 0f), Tinta.Caqui, V(0f, 0f, 90f));
                    e.Caja(Hueso.Cadera, 0.34f, 0.1f, 0.09f, V(0f, -0.02f, -0.12f), Tinta.OlivaOscuro);
                    e.Esfera(Hueso.Cabeza, 0.11f, V(0f, 0.08f, 0f), Tinta.OlivaOscuro);
                    break;

                case "apoyo-05":   // tubo largo apuntando al cielo, caja de mira y antena-radar en la espalda
                    e.Cilindro(Hueso.Pecho, 0.05f, 0.82f, V(0.14f, 0.27f, 0.02f), Tinta.Desierto, V(55f, 0f, 0f), 10);
                    e.Cilindro(Hueso.Pecho, 0.062f, 0.06f, V(0.14f, 0.5f, 0.355f), Tinta.Negro, V(55f, 0f, 0f), 10);
                    e.Caja(Hueso.Pecho, 0.09f, 0.11f, 0.06f, V(0.05f, 0.26f, 0.12f), Tinta.Gris);
                    e.Barra(Hueso.Pecho, V(-0.1f, 0f, -0.13f), V(-0.14f, 0.42f, -0.16f), 0.012f, Tinta.Metal);
                    e.Cilindro(Hueso.Pecho, 0.13f, 0.025f, V(-0.14f, 0.45f, -0.16f), Tinta.Celeste, V(60f, 0f, 0f), 10);
                    e.Caja(Hueso.Pecho, 0.2f, 0.18f, 0.09f, V(0f, -0.02f, -0.14f), Tinta.Gris);
                    e.Caja(Hueso.Cabeza, 0.19f, 0.05f, 0.08f, V(0f, 0.07f, 0.08f), Tinta.Negro);
                    e.Cilindro(Hueso.Cabeza, 0.055f, 0.04f, V(0.09f, 0.04f, 0f), Tinta.Amarillo, V(0f, 0f, 90f));
                    e.Cilindro(Hueso.Cabeza, 0.055f, 0.04f, V(-0.09f, 0.04f, 0f), Tinta.Amarillo, V(0f, 0f, 90f));
                    break;

                case "apoyo-06":   // radio alta con antena de latigo, prismaticos, portaplanos y gorra con visera
                    e.Caja(Hueso.Pecho, 0.22f, 0.27f, 0.12f, V(0f, -0.01f, -0.16f), Tinta.OlivaOscuro);
                    e.Barra(Hueso.Pecho, V(0.08f, 0.12f, -0.17f), V(0.13f, 0.75f, -0.24f), 0.008f, Tinta.Negro);
                    e.Esfera(Hueso.Pecho, 0.022f, V(0.13f, 0.76f, -0.24f), Tinta.Rojo, true);
                    e.Cono(Hueso.Cabeza, 0.1f, 0.09f, 0.05f, V(0f, 0.11f, 0f), Tinta.Caqui);
                    e.Caja(Hueso.Cabeza, 0.13f, 0.015f, 0.09f, V(0f, 0.09f, 0.12f), Tinta.Caqui);
                    e.Caja(Hueso.Cadera, 0.04f, 0.2f, 0.17f, V(-0.17f, -0.08f, 0.02f), Tinta.Cuero);
                    e.Prop(1);   // prismaticos en la cara
                    e.Cilindro(Hueso.ManoD, 0.032f, 0.1f, V(-0.035f, 0.02f, 0.04f), Tinta.Negro, V(90f, 0f, 0f));
                    e.Cilindro(Hueso.ManoD, 0.032f, 0.1f, V(-0.11f, 0.02f, 0.04f), Tinta.Negro, V(90f, 0f, 0f));
                    e.SinProp();
                    e.Prop(2);   // microtelefono
                    e.Caja(Hueso.ManoI, 0.035f, 0.11f, 0.04f, V(0f, 0.02f, 0.02f), Tinta.Negro);
                    e.SinProp();
                    break;
            }
        }

        public override void Porte(FichaDeSoldado f, float t, float metros, ref PoseSoldado p)
        {
            switch (f.Id)
            {
                case "apoyo-01": p.manoD.Poner(0.12f, -0.22f, 0.12f); p.manoI.Poner(0.0f, -0.2f, 0.24f); p.torsoX += 6f; break;
                case "apoyo-02": p.manoD.Poner(0.13f, 0.02f, 0.1f); p.manoI.Poner(-0.13f, -0.26f, 0.03f); p.torsoX += 10f; break;
                case "apoyo-03": p.manoD.Poner(0.14f, 0.05f, 0.17f); p.manoI.Poner(0.1f, 0.02f, 0.26f); p.torsoZ += -4f; break;
                case "apoyo-04": p.manoD.Poner(0.1f, -0.2f, 0.1f); p.manoI.Poner(-0.01f, -0.17f, 0.22f); p.torsoY += 14f; break;
                case "apoyo-05": p.manoD.Poner(0.13f, 0.04f, 0.13f); p.manoI.Poner(0.09f, 0.14f, 0.2f); p.cabezaX += -12f; break;
                case "apoyo-06": p.manoD.Poner(0.07f, -0.12f, 0.17f); p.manoI.Poner(-0.15f, -0.27f, 0.02f); p.mostrar |= 1u << 1; break;
            }
        }

        public override float DuracionPropio(FichaDeSoldado f)
        {
            switch (f.Id)
            {
                case "apoyo-01": return 2.4f; case "apoyo-02": return 2.2f; case "apoyo-03": return 2.0f;
                case "apoyo-04": return 1.8f; case "apoyo-05": return 3.0f; default: return 2.8f;
            }
        }

        static void Rodilla(ref PoseSoldado p, float k)
        {
            p.caida = 0.2f * k;
            p.pieD.Poner(0.09f, 0f, -0.2f, k); p.pieI.Poner(-0.1f, 0f, 0.13f, k);
        }

        public override void Propio(FichaDeSoldado f, float t, ref PoseSoldado p)
        {
            float u = Mathf.Repeat(t / DuracionPropio(f), 1f);
            switch (f.Id)
            {
                case "apoyo-01":   // descarga el tripode de la espalda, lo clava y alimenta la cinta
                {
                    Rodilla(ref p, PoseSoldado.Tramo(u, 0f, 0.2f) - PoseSoldado.Tramo(u, 0.9f, 1f));
                    float alza = PoseSoldado.Tramo(u, 0.05f, 0.25f), baja = PoseSoldado.Tramo(u, 0.3f, 0.45f);
                    var arriba = new Vector3(0.14f, 0.2f, -0.02f); var piso = new Vector3(0.14f, -0.24f, 0.24f);
                    var d = Vector3.Lerp(arriba, piso, baja); p.manoD.Poner(d.x, d.y, d.z, alza);
                    p.manoI.Poner(-d.x, d.y, d.z, alza);
                    p.torsoX += 30f * baja; p.cabezaX += 15f * baja;
                    if (u > 0.45f) { p.mostrar |= 1u << 1; float tira = PoseSoldado.Onda01(u, 6f); p.manoI.Poner(-0.14f - 0.08f * tira, -0.16f, 0.22f); p.manoD.Poner(0.06f, -0.15f, 0.24f); p.torsoY += -8f * tira; }
                    break;
                }
                case "apoyo-02":   // rodilla en tierra, sube la granada, la deja caer en la boca y se tapa los oidos
                {
                    Rodilla(ref p, 1f); p.mostrar |= 1u << 1;
                    float sube = PoseSoldado.Tramo(u, 0f, 0.35f), suelta = PoseSoldado.Tramo(u, 0.4f, 0.55f), tapa = PoseSoldado.Tramo(u, 0.55f, 0.7f) - PoseSoldado.Tramo(u, 0.9f, 1f);
                    var mano = Vector3.Lerp(new Vector3(-0.1f, -0.2f, 0.1f), new Vector3(0.11f, 0.06f, 0.2f), sube);
                    mano = Vector3.Lerp(mano, new Vector3(0.12f, -0.06f, 0.18f), suelta);
                    mano = Vector3.Lerp(mano, new Vector3(-0.09f, 0.12f, 0.02f), tapa);
                    p.manoI.Poner(mano.x, mano.y, mano.z);
                    var der = Vector3.Lerp(new Vector3(0.13f, -0.12f, 0.2f), new Vector3(0.09f, 0.12f, 0.02f), tapa);
                    p.manoD.Poner(der.x, der.y, der.z);
                    if (u < 0.45f) p.mostrar |= 1u << 2;
                    p.torsoX += 12f + 22f * tapa; p.torsoY += -25f * tapa; p.cabezaX += 20f * tapa;
                    break;
                }
                case "apoyo-03":   // hombrea el tubo, comprueba la mira y la zona de atras
                {
                    float sube = PoseSoldado.Tramo(u, 0f, 0.3f), mira = PoseSoldado.Tramo(u, 0.35f, 0.5f) - PoseSoldado.Tramo(u, 0.62f, 0.75f);
                    Rodilla(ref p, PoseSoldado.Tramo(u, 0.1f, 0.4f) - PoseSoldado.Tramo(u, 0.9f, 1f));
                    p.manoD.Poner(0.14f, 0.05f, 0.17f, sube); p.manoI.Poner(0.1f, 0.03f, 0.27f, sube);
                    p.torsoY += 55f * mira; p.cabezaY += 75f * mira; p.torsoZ += -8f * sube;
                    break;
                }
                case "apoyo-04":   // abre el arma, gira el tambor a manotazos y cierra
                {
                    float abre = PoseSoldado.Tramo(u, 0f, 0.15f) - PoseSoldado.Tramo(u, 0.82f, 0.95f);
                    p.manoD.Poner(0.08f, -0.2f + 0.06f * abre, 0.16f);
                    float golpe = u > 0.2f && u < 0.8f ? PoseSoldado.Onda01(u - 0.2f, 5f) : 0f;
                    p.manoI.Poner(-0.04f - 0.1f * golpe, -0.14f + 0.1f * golpe, 0.2f);
                    p.torsoX += 16f * abre; p.cabezaX += 22f * abre; p.torsoY += 14f - 10f * golpe;
                    break;
                }
                case "apoyo-05":   // barre el cielo con el tubo arriba de un lado a otro
                {
                    float barre = PoseSoldado.Onda(u, 1f);
                    p.torsoY = 55f * barre; p.torsoX = -20f - 6f * PoseSoldado.Onda01(u, 2f); p.cabezaX = -22f; p.cabezaY = 12f * barre;
                    p.manoD.Poner(0.13f, 0.08f, 0.14f); p.manoI.Poner(0.08f, 0.2f, 0.19f);
                    p.pieD.Poner(0.14f, 0f, -0.05f); p.pieI.Poner(-0.14f, 0f, 0.07f);
                    break;
                }
                case "apoyo-06":   // mira por los prismaticos, barre, toma el microtelefono y da la orden bajando el brazo
                {
                    float ojos = PoseSoldado.Tramo(u, 0f, 0.15f) - PoseSoldado.Tramo(u, 0.45f, 0.55f);
                    float radio = PoseSoldado.Tramo(u, 0.5f, 0.6f) - PoseSoldado.Tramo(u, 0.88f, 0.98f);
                    float orden = PoseSoldado.Tramo(u, 0.72f, 0.8f);
                    var d = Vector3.Lerp(new Vector3(0.07f, -0.12f, 0.17f), new Vector3(0.07f, 0.13f, 0.11f), ojos);
                    if (u > 0.6f) d = Vector3.Lerp(Vector3.Lerp(d, new Vector3(0.2f, 0.27f, 0.08f), PoseSoldado.Tramo(u, 0.6f, 0.72f)), new Vector3(0.12f, 0.0f, 0.3f), orden);
                    p.manoD.Poner(d.x, d.y, d.z);
                    var i = Vector3.Lerp(new Vector3(-0.15f, -0.27f, 0.02f), new Vector3(-0.05f, 0.11f, 0.1f), radio);
                    i = Vector3.Lerp(i, new Vector3(-0.02f, 0.13f, 0.1f), ojos); p.manoI.Poner(i.x, i.y, i.z);
                    p.torsoY += 22f * ojos * PoseSoldado.Onda(u, 3f); p.cabezaY += 15f * ojos * PoseSoldado.Onda(u, 3f); p.cabezaX += -6f * ojos;
                    if (ojos > 0.3f) p.mostrar |= 1u << 1;
                    if (radio > 0.3f) p.mostrar |= 1u << 2;
                    break;
                }
            }
        }

        public override void Atacar(FichaDeSoldado f, float t, ref PoseSoldado p)
        {
            float subir = PoseSoldado.Suave(t / Mathf.Max(0.1f, f.Aviso));
            float golpe = t > f.Aviso ? Mathf.Max(0f, PoseSoldado.Onda(t - f.Aviso, 6f)) : 0f;
            switch (f.Id)
            {
                case "apoyo-01":   // de rodillas detras del tripode, sacudido por la rafaga
                    Rodilla(ref p, subir); p.mostrar |= 1u << 1;
                    p.manoD.Poner(0.07f, -0.14f, 0.23f - 0.025f * golpe, subir); p.manoI.Poner(-0.07f, -0.14f, 0.23f - 0.025f * golpe, subir);
                    p.torsoX += 18f * subir - 6f * golpe;
                    break;
                case "apoyo-02": Propio(f, Mathf.Min(t, DuracionPropio(f) * 0.95f), ref p); break;
                case "apoyo-03":
                    Rodilla(ref p, subir);
                    p.manoD.Poner(0.14f, 0.05f, 0.17f, subir); p.manoI.Poner(0.1f, 0.03f, 0.27f, subir);
                    p.torsoX += 8f * subir - 16f * golpe; p.torsoZ += -9f * subir; p.cabezaY += -10f * subir;
                    break;
                case "apoyo-04":   // desde la cadera, piernas abiertas
                    p.pieD.Poner(0.15f, 0f, -0.1f, subir); p.pieI.Poner(-0.13f, 0f, 0.11f, subir); p.caida = 0.04f * subir;
                    p.manoD.Poner(0.11f, -0.2f, 0.11f - 0.05f * golpe, subir); p.manoI.Poner(0.0f, -0.15f, 0.23f - 0.05f * golpe, subir);
                    p.torsoX += -9f * golpe; p.torsoY += 16f * subir;
                    break;
                case "apoyo-05":
                    p.manoD.Poner(0.13f, 0.08f, 0.14f, subir); p.manoI.Poner(0.08f, 0.2f, 0.19f, subir);
                    p.torsoX += -26f * subir - 8f * golpe; p.cabezaX += -26f * subir;
                    p.pieD.Poner(0.11f, 0f, -0.13f, subir); p.pieI.Poner(-0.11f, 0f, 0.1f, subir);
                    break;
                default:   // el observador: brazo arriba y lo baja de golpe
                {
                    float baja = PoseSoldado.Tramo(t, f.Aviso * 0.7f, f.Aviso);
                    var d = Vector3.Lerp(new Vector3(0.18f, 0.3f, 0.08f), new Vector3(0.12f, -0.02f, 0.3f), baja);
                    p.manoD.Poner(d.x, d.y, d.z, subir); p.manoI.Poner(-0.05f, 0.11f, 0.1f, subir);
                    p.torsoX += -6f * subir + 16f * baja; p.mostrar |= 1u << 2;
                    break;
                }
            }
        }

        public override float DuracionAtaque(FichaDeSoldado f) => f.Id == "apoyo-02" ? 2.1f : f.Aviso + 0.6f;
    }
}
