using UnityEngine;
using SP.Vida;

namespace SP.Vida.Tropa
{
    // Reconocimiento: siluetas de explorar y acechar. Cada tipo se reconoce por lo que lleva puesto.
    [FamiliaVida("recon", "soldados")]
    public sealed class FamiliaRecon : FamiliaDeVista
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        // Bits de props.
        const uint Cayado = 1u << 1;      // baston plantado
        const uint Senalando = 1u << 2;   // baston horizontal
        const uint Velamen = 1u << 3;     // campana del paracaidas
        const uint Virote = 1u << 4;      // virote puesto en la ballesta
        const uint EnMano = 1u << 1;      // (francotirador) fusil en la mano
        const uint Tendida = 1u << 2;     // (francotirador) fusil sobre el bipode

        public override void Equipar(FichaDeSoldado f, Equipo e)
        {
            e.OcultaArmaDelJuego = true;
            switch (f.Id)
            {
                case "recon-01": Explorador(e); break;
                case "recon-02": Francotirador(e); break;
                case "recon-03": Telemetro(e); break;
                case "recon-04": Comando(e); break;
                case "recon-05": Paracaidista(e); break;
                case "recon-06": Buzo(e); break;
            }
        }

        // Sombrero de ala muy ancha, baston mas alto que la cabeza con cintas y carabina cruzada a la espalda.
        static void Explorador(Equipo e)
        {
            e.Cilindro(Hueso.Cabeza, 0.24f, 0.014f, V(0f, 0.085f, 0f), Tinta.Caqui, default, 14);
            e.Cono(Hueso.Cabeza, 0.09f, 0.06f, 0.08f, V(0f, 0.13f, 0f), Tinta.Caqui, default, 10);
            e.Cilindro(Hueso.Cabeza, 0.092f, 0.018f, V(0f, 0.105f, 0f), Tinta.Cuero, default, 10);
            e.Barra(Hueso.Pecho, V(0.17f, -0.2f, -0.13f), V(-0.14f, 0.23f, -0.13f), 0.022f, Tinta.Madera);
            e.Barra(Hueso.Pecho, V(-0.02f, 0.06f, -0.13f), V(-0.17f, 0.27f, -0.13f), 0.011f, Tinta.Negro);
            e.Caja(Hueso.Cadera, 0.11f, 0.12f, 0.07f, V(0.15f, -0.04f, -0.03f), Tinta.Cuero);
            e.Caja(Hueso.Pecho, 0.24f, 0.07f, 0.17f, V(0f, 0.09f, 0f), Tinta.Desierto, default, 0.025f);   // panuelo al cuello

            e.Prop(1);   // cayado plantado a la izquierda
            e.Barra(Hueso.Piso, V(-0.22f, 0f, 0.1f), V(-0.22f, 1.2f, 0.1f), 0.015f, Tinta.Madera);
            e.Esfera(Hueso.Piso, 0.028f, V(-0.22f, 1.21f, 0.1f), Tinta.Laton);
            e.Caja(Hueso.Piso, 0.012f, 0.17f, 0.05f, V(-0.245f, 1.08f, 0.09f), Tinta.Rojo, V(0f, 0f, -16f));
            e.Caja(Hueso.Piso, 0.012f, 0.13f, 0.045f, V(-0.195f, 1.1f, 0.11f), Tinta.Amarillo, V(0f, 0f, 18f));
            e.SinProp();
            e.Prop(2);   // cayado tendido hacia adelante: senala
            e.Barra(Hueso.Pecho, V(-0.17f, 0.01f, -0.16f), V(-0.17f, 0.01f, 0.95f), 0.015f, Tinta.Madera);
            e.Esfera(Hueso.Pecho, 0.028f, V(-0.17f, 0.01f, 0.96f), Tinta.Laton);
            e.Caja(Hueso.Pecho, 0.012f, 0.17f, 0.05f, V(-0.17f, -0.08f, 0.82f), Tinta.Rojo);
            e.Caja(Hueso.Pecho, 0.012f, 0.13f, 0.045f, V(-0.17f, -0.06f, 0.88f), Tinta.Amarillo);
            e.SinProp();
        }

        // Ghillie: monticulo de ramas tras la cabeza y los hombros, tiras hasta las pantorrillas y un fusil larguisimo.
        static void Francotirador(Equipo e)
        {
            e.Esfera(Hueso.Pecho, 0.16f, V(-0.05f, 0.13f, -0.19f), Tinta.OlivaOscuro);
            e.Esfera(Hueso.Pecho, 0.11f, V(0.1f, 0.05f, -0.17f), Tinta.Oliva);
            e.Esfera(Hueso.Pecho, 0.09f, V(-0.1f, 0.3f, -0.16f), Tinta.Oliva);
            for (int i = 0; i < 7; i++)
            {
                float x = -0.19f + i * 0.055f;
                e.Cono(Hueso.Pecho, 0.028f, 0f, 0.2f + (i % 3) * 0.05f, V(x, 0.27f + (i % 2) * 0.06f - i * 0.012f, -0.2f), i % 2 == 0 ? Tinta.Oliva : Tinta.Marron, V(-35f, 0f, 28f - i * 10f), 5);
            }
            for (int i = 0; i < 6; i++)
            {
                float x = -0.17f + i * 0.068f;
                e.Caja(Hueso.Pecho, 0.035f, 0.42f - (i % 2) * 0.07f, 0.014f, V(x, -0.18f, -0.16f - (i % 3) * 0.02f), i % 3 == 0 ? Tinta.Marron : Tinta.OlivaOscuro, V(8f, 0f, x * 30f));
                e.Caja(Hueso.Cadera, 0.035f, 0.33f - (i % 3) * 0.04f, 0.014f, V(x * 1.1f, -0.19f, -0.13f), i % 2 == 0 ? Tinta.Oliva : Tinta.Caqui, V(10f, 0f, x * 35f));
            }
            e.Esfera(Hueso.Cabeza, 0.1f, V(0f, 0.08f, -0.02f), Tinta.Oliva);
            e.Caja(Hueso.Cabeza, 0.17f, 0.05f, 0.012f, V(0f, 0.015f, -0.09f), Tinta.OlivaOscuro);
            // fusil antimaterial de 0,9 H: en la mano (de pie) o tendido sobre su bipode (cuerpo a tierra)
            e.Prop(1);
            Antimaterial(e, Hueso.ManoD, Vector3.zero);
            e.SinProp();
            e.Prop(2);
            Antimaterial(e, Hueso.Piso, V(0.07f, 0.13f, 0.3f));
            e.SinProp();
        }

        static void Antimaterial(Equipo e, Hueso h, Vector3 o)
        {
            e.Caja(h, 0.045f, 0.08f, 0.24f, o + V(0f, 0.0f, -0.08f), Tinta.Marron);
            e.Caja(h, 0.05f, 0.065f, 0.2f, o + V(0f, 0.015f, 0.12f), Tinta.GrisOscuro);
            e.Cilindro(h, 0.016f, 0.5f, o + V(0f, 0.02f, 0.46f), Tinta.Metal, V(90f, 0f, 0f));
            e.Caja(h, 0.065f, 0.045f, 0.075f, o + V(0f, 0.02f, 0.73f), Tinta.Negro);
            e.Cilindro(h, 0.028f, 0.18f, o + V(0f, 0.085f, 0.1f), Tinta.Negro, V(90f, 0f, 0f));
            e.Barra(h, o + V(0f, 0.01f, 0.42f), o + V(0.06f, -0.12f, 0.42f), 0.008f, Tinta.Negro);
            e.Barra(h, o + V(0f, 0.01f, 0.42f), o + V(-0.06f, -0.12f, 0.42f), 0.008f, Tinta.Negro);
        }

        // Telemetro de coincidencia: barra de un metro a la altura de los ojos, arnes y tripode plegado atras.
        static void Telemetro(Equipo e)
        {
            e.Cilindro(Hueso.Cabeza, 0.02f, 0.58f, V(0f, 0.045f, 0.12f), Tinta.Gris, V(0f, 0f, 90f));
            for (int s = -1; s <= 1; s += 2)
            {
                e.Cilindro(Hueso.Cabeza, 0.048f, 0.11f, V(s * 0.3f, 0.045f, 0.13f), Tinta.Gris, V(90f, 0f, 0f), 10);
                e.Cilindro(Hueso.Cabeza, 0.04f, 0.012f, V(s * 0.3f, 0.045f, 0.188f), Tinta.Celeste, V(90f, 0f, 0f), 10, true);
                e.Cilindro(Hueso.Cabeza, 0.03f, 0.035f, V(s * 0.19f, 0.045f, 0.12f), Tinta.Negro, V(0f, 0f, 90f));
                e.Barra(Hueso.Pecho, V(s * 0.08f, 0.1f, 0.09f), V(s * 0.05f, -0.14f, 0.11f), 0.012f, Tinta.Cuero);
            }
            e.Caja(Hueso.Cabeza, 0.1f, 0.055f, 0.05f, V(0f, 0.045f, 0.105f), Tinta.Negro);
            e.Caja(Hueso.Pecho, 0.16f, 0.09f, 0.04f, V(0f, -0.08f, 0.11f), Tinta.Cuero);
            for (int i = -1; i <= 1; i++) e.Barra(Hueso.Pecho, V(i * 0.012f, 0.05f, -0.14f), V(i * 0.13f, -0.3f, -0.22f), 0.014f, Tinta.Madera);
            e.Cilindro(Hueso.Pecho, 0.045f, 0.06f, V(0f, 0.08f, -0.14f), Tinta.Metal);
            e.Cono(Hueso.Cabeza, 0.085f, 0.08f, 0.045f, V(0f, 0.125f, -0.01f), Tinta.Azul);
            // subfusil colgado a la cadera
            e.Caja(Hueso.Cadera, 0.04f, 0.07f, 0.2f, V(0.16f, -0.02f, 0.03f), Tinta.Negro);
        }

        // Cuatro tubos de vision nocturna que salen de la cara, ballesta en T y carcaj cuadrado.
        static void Comando(Equipo e)
        {
            for (int i = 0; i < 4; i++)
            {
                float x = -0.075f + i * 0.05f;
                float largo = i == 0 || i == 3 ? 0.09f : 0.12f;
                e.Cilindro(Hueso.Cabeza, 0.024f, largo, V(x, 0.055f, 0.085f + largo * 0.5f), Tinta.Negro, V(90f, 0f, 0f));
                e.Cilindro(Hueso.Cabeza, 0.019f, 0.01f, V(x, 0.055f, 0.09f + largo), Tinta.Verde, V(90f, 0f, 0f), 8, true);
            }
            e.Caja(Hueso.Cabeza, 0.19f, 0.04f, 0.04f, V(0f, 0.09f, 0.075f), Tinta.GrisOscuro);
            e.Esfera(Hueso.Cabeza, 0.095f, V(0f, 0.075f, -0.015f), Tinta.Negro);
            // ballesta: culata y arcos anchos
            e.Caja(Hueso.ManoD, 0.035f, 0.055f, 0.34f, V(0f, 0.01f, 0.07f), Tinta.Marron);
            e.Barra(Hueso.ManoD, V(0f, 0.025f, 0.23f), V(0.26f, 0.025f, 0.13f), 0.016f, Tinta.GrisOscuro);
            e.Barra(Hueso.ManoD, V(0f, 0.025f, 0.23f), V(-0.26f, 0.025f, 0.13f), 0.016f, Tinta.GrisOscuro);
            e.Barra(Hueso.ManoD, V(0.26f, 0.025f, 0.13f), V(0f, 0.035f, 0.03f), 0.004f, Tinta.Blanco);
            e.Barra(Hueso.ManoD, V(-0.26f, 0.025f, 0.13f), V(0f, 0.035f, 0.03f), 0.004f, Tinta.Blanco);
            e.Barra(Hueso.ManoD, V(-0.035f, 0.02f, 0.28f), V(0.035f, 0.02f, 0.28f), 0.012f, Tinta.Metal);   // estribera
            e.Prop(4);
            e.Barra(Hueso.ManoD, V(0f, 0.05f, 0.03f), V(0f, 0.05f, 0.31f), 0.008f, Tinta.Metal);
            e.Cono(Hueso.ManoD, 0.018f, 0f, 0.05f, V(0f, 0.05f, 0.33f), Tinta.Rojo, V(90f, 0f, 0f), 5);
            e.SinProp();
            e.Caja(Hueso.Cadera, 0.09f, 0.2f, 0.11f, V(0.18f, -0.09f, -0.02f), Tinta.GrisOscuro);
            for (int i = 0; i < 4; i++) e.Barra(Hueso.Cadera, V(0.155f + (i % 2) * 0.04f, 0f, -0.05f + (i / 2) * 0.05f), V(0.17f + (i % 2) * 0.05f, 0.09f, -0.09f + (i / 2) * 0.05f), 0.007f, Tinta.Rojo);
        }

        // Tres bultos de perfil: paracaidas alto a la espalda, reserva en la barriga y bolsa entre las rodillas.
        static void Paracaidista(Equipo e)
        {
            e.Caja(Hueso.Pecho, 0.27f, 0.29f, 0.15f, V(0f, 0.04f, -0.17f), Tinta.OlivaOscuro, default, 0.05f);
            e.Caja(Hueso.Pecho, 0.21f, 0.06f, 0.11f, V(0f, 0.21f, -0.16f), Tinta.Oliva, default, 0.02f);
            e.Caja(Hueso.Columna, 0.23f, 0.13f, 0.12f, V(0f, -0.02f, 0.14f), Tinta.Desierto, default, 0.04f);
            e.Caja(Hueso.Columna, 0.05f, 0.03f, 0.02f, V(0.07f, -0.02f, 0.21f), Tinta.Rojo);
            e.Caja(Hueso.Cadera, 0.13f, 0.17f, 0.12f, V(0f, -0.2f, 0.11f), Tinta.Oliva, default, 0.035f);
            e.Barra(Hueso.Cadera, V(-0.04f, 0f, 0.09f), V(-0.04f, -0.13f, 0.11f), 0.009f, Tinta.Cuero);
            e.Barra(Hueso.Cadera, V(0.04f, 0f, 0.09f), V(0.04f, -0.13f, 0.11f), 0.009f, Tinta.Cuero);
            for (int s = -1; s <= 1; s += 2) e.Barra(Hueso.Pecho, V(s * 0.09f, 0.15f, -0.05f), V(s * 0.075f, -0.1f, 0.11f), 0.015f, Tinta.Cuero);
            e.Esfera(Hueso.Cabeza, 0.105f, V(0f, 0.07f, 0f), Tinta.Verde);
            e.Caja(Hueso.Cabeza, 0.15f, 0.035f, 0.03f, V(0f, 0.07f, 0.1f), Tinta.Negro);
            // subfusil plegable
            e.Caja(Hueso.ManoD, 0.04f, 0.065f, 0.17f, V(0f, 0.01f, 0.06f), Tinta.Negro);
            e.Cilindro(Hueso.ManoD, 0.014f, 0.1f, V(0f, 0.02f, 0.19f), Tinta.Metal, V(90f, 0f, 0f));
            e.Caja(Hueso.ManoD, 0.022f, 0.11f, 0.035f, V(0f, -0.06f, 0.08f), Tinta.GrisOscuro);

            e.Prop(3);   // campana abierta con sus cuerdas
            e.Torno(Hueso.Pecho, 12, V(0f, 0.82f, -0.05f), Tinta.Desierto, Vector3.zero,
                new Vector2(0.52f, 0f), new Vector2(0.46f, 0.12f), new Vector2(0.28f, 0.22f), new Vector2(0f, 0.26f));
            e.Torno(Hueso.Pecho, 12, V(0f, 0.815f, -0.05f), Tinta.Rojo, Vector3.zero,
                new Vector2(0f, 0.2f), new Vector2(0.27f, 0.17f), new Vector2(0.5f, 0f));
            for (int s = -1; s <= 1; s += 2)
            {
                e.Barra(Hueso.Pecho, V(s * 0.1f, 0.12f, -0.03f), V(s * 0.46f, 0.84f, -0.05f), 0.005f, Tinta.Blanco, 4);
                e.Barra(Hueso.Pecho, V(s * 0.1f, 0.12f, -0.03f), V(s * 0.2f, 0.84f, 0.38f), 0.005f, Tinta.Blanco, 4);
                e.Barra(Hueso.Pecho, V(s * 0.1f, 0.12f, -0.03f), V(s * 0.2f, 0.84f, -0.48f), 0.005f, Tinta.Blanco, 4);
            }
            e.SinProp();
        }

        // Dos botellas, aletas largas, mascara con tubo por encima de la cabeza y arpon.
        static void Buzo(Equipo e)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                e.Cilindro(Hueso.Pecho, 0.066f, 0.4f, V(s * 0.072f, -0.02f, -0.18f), Tinta.Amarillo, default, 10);
                e.Esfera(Hueso.Pecho, 0.064f, V(s * 0.072f, 0.18f, -0.18f), Tinta.Amarillo);
                e.Cilindro(Hueso.Pecho, 0.02f, 0.06f, V(s * 0.072f, 0.26f, -0.18f), Tinta.Metal);
            }
            e.Barra(Hueso.Pecho, V(-0.07f, 0.27f, -0.18f), V(0.07f, 0.27f, -0.18f), 0.012f, Tinta.Negro);
            foreach (var h in new[] { Hueso.PieD, Hueso.PieI })
            {
                e.Caja(h, 0.075f, 0.022f, 0.12f, V(0f, -0.028f, 0.09f), Tinta.Goma);
                e.Caja(h, 0.15f, 0.014f, 0.21f, V(0f, -0.034f, 0.25f), Tinta.Naranja);
            }
            e.Caja(Hueso.Cabeza, 0.17f, 0.085f, 0.055f, V(0f, 0.045f, 0.1f), Tinta.Negro, default, 0.02f);
            e.Caja(Hueso.Cabeza, 0.14f, 0.055f, 0.012f, V(0f, 0.045f, 0.13f), Tinta.Celeste);
            e.Barra(Hueso.Cabeza, V(0.1f, 0f, 0.07f), V(0.11f, 0.24f, 0f), 0.016f, Tinta.Naranja);
            e.Barra(Hueso.Cabeza, V(0.11f, 0.24f, 0f), V(0.11f, 0.26f, 0.06f), 0.016f, Tinta.Naranja);
            e.Esfera(Hueso.Cabeza, 0.092f, V(0f, 0.06f, -0.015f), Tinta.Goma);
            // arpon
            e.Caja(Hueso.ManoD, 0.04f, 0.07f, 0.22f, V(0f, 0.01f, 0.04f), Tinta.GrisOscuro);
            e.Cilindro(Hueso.ManoD, 0.012f, 0.56f, V(0f, 0.035f, 0.3f), Tinta.Metal, V(90f, 0f, 0f), 6);
            e.Cono(Hueso.ManoD, 0.035f, 0f, 0.1f, V(0f, 0.035f, 0.63f), Tinta.Rojo, V(90f, 0f, 0f), 4);
            e.Cilindro(Hueso.Cadera, 0.05f, 0.045f, V(-0.16f, -0.02f, 0f), Tinta.Laton, V(0f, 0f, 90f), 10);
        }

        // ---------------------------------------------------------------- posturas de base
        static PoseSoldado Pose(Vector3 manoD, Vector3 manoI, Vector3 pieD, Vector3 pieI, float caida = 0f, float torsoX = 0f, float torsoY = 0f,
            float cabezaX = 0f, float cabezaY = 0f, uint mostrar = 0u, float cabeceo = 0f, float rolido = 0f, float lado = 0f, float torsoZ = 0f)
        {
            var p = new PoseSoldado { caida = caida, torsoX = torsoX, torsoY = torsoY, torsoZ = torsoZ, cabezaX = cabezaX, cabezaY = cabezaY, mostrar = mostrar, cabeceo = cabeceo, rolido = rolido, lado = lado };
            p.manoD.Poner(manoD.x, manoD.y, manoD.z);
            p.manoI.Poner(manoI.x, manoI.y, manoI.z);
            p.pieD.Poner(pieD.x, pieD.y, pieD.z);
            p.pieI.Poner(pieI.x, pieI.y, pieI.z);
            return p;
        }

        struct Clave
        {
            public float u; public PoseSoldado p;
            public Clave(float u, PoseSoldado p) { this.u = u; this.p = p; }
        }

        // Interpola entre claves (cada tramo arranca y frena suave). La ultima clave repite la primera.
        static PoseSoldado Seguir(Clave[] c, float u)
        {
            for (int i = 1; i < c.Length; i++)
                if (u <= c[i].u) return PoseSoldado.Mezcla(c[i - 1].p, c[i].p, PoseSoldado.Tramo(u, c[i - 1].u, c[i].u));
            return c[c.Length - 1].p;
        }

        static readonly Vector3 PieD0 = V(0.075f, 0f, 0f), PieI0 = V(-0.075f, 0f, 0f);
        static readonly Vector3 BrazoD0 = V(0.16f, -0.27f, 0.03f), BrazoI0 = V(-0.16f, -0.27f, 0.03f);

        // ---------------------------------------------------------------- RASTRO: cuclillas, barrido con la palma, senalar
        static readonly Vector3 CayadoMano = V(-0.22f, -0.18f, 0.1f);
        static readonly Clave[] leer = ArmarLeer();
        static Clave[] ArmarLeer()
        {
            var apoyo = V(-0.21f, -0.17f, 0.13f);
            var pd = V(0.12f, 0f, -0.14f); var pi = V(-0.13f, 0f, 0.13f);
            var parado = Pose(BrazoD0, CayadoMano, PieD0, PieI0, mostrar: Cayado);
            return new[]
            {
                new Clave(0f, parado),
                new Clave(0.14f, Pose(V(0.27f, -0.3f, 0.14f), apoyo, pd, pi, caida: 0.25f, torsoX: 34f, cabezaX: -6f, cabezaY: 20f, mostrar: Cayado)),
                new Clave(0.27f, Pose(V(0.08f, -0.37f, 0.27f), apoyo, pd, pi, caida: 0.26f, torsoX: 40f, cabezaX: -8f, mostrar: Cayado)),
                new Clave(0.39f, Pose(V(-0.09f, -0.34f, 0.22f), apoyo, pd, pi, caida: 0.25f, torsoX: 36f, torsoY: -16f, cabezaX: -8f, cabezaY: -18f, mostrar: Cayado)),
                new Clave(0.52f, Pose(V(0.03f, 0.1f, 0.12f), apoyo, pd, pi, caida: 0.24f, torsoX: 8f, cabezaX: 14f, mostrar: Cayado)),
                new Clave(0.65f, Pose(V(0.1f, -0.12f, 0.14f), apoyo, pd, pi, caida: 0.2f, torsoX: 10f, torsoY: 20f, cabezaX: -8f, cabezaY: 55f, mostrar: Cayado)),
                new Clave(0.8f, Pose(V(0.17f, -0.24f, -0.05f), V(-0.17f, 0.01f, 0.24f), V(0.08f, 0f, -0.14f), V(-0.09f, 0f, 0.14f), torsoX: 6f, cabezaX: -4f, mostrar: Senalando)),
                new Clave(0.9f, Pose(V(0.17f, -0.24f, -0.05f), V(-0.17f, 0.01f, 0.26f), V(0.08f, 0f, -0.14f), V(-0.09f, 0f, 0.14f), torsoX: 9f, cabezaX: -8f, mostrar: Senalando)),
                new Clave(1f, parado),
            };
        }

        // ---------------------------------------------------------------- SIGILO: cuerpo a tierra
        // Tendido sin girar el cuerpo entero: cadera al piso, torso volcado y las piernas estiradas atras en V (los pies apoyan).
        static PoseSoldado Tumbado(Vector3 manoD, Vector3 manoI, float torsoX = 102f, float cabezaX = -76f, float lado = 0f, float cabezaY = 0f)
        {
            var p = Pose(manoD, manoI, V(0.17f + lado, 0f, -0.45f), V(-0.17f + lado, 0f, -0.45f), caida: 0.43f, torsoX: torsoX, cabezaX: cabezaX, lado: lado, cabezaY: cabezaY, mostrar: Tendida);
            p.avance = -0.1f;
            return p;
        }

        static readonly Vector3 GatilloTumbado = V(0.08f, 0.19f, 0.04f), ApoyoTumbado = V(-0.02f, 0.3f, 0.04f);
        static readonly PoseSoldado fusilColgado = Pose(V(0.15f, -0.22f, 0.04f), V(0.02f, -0.19f, 0.15f), PieD0, PieI0, torsoX: 16f, cabezaX: -10f, mostrar: EnMano);
        static readonly PoseSoldado agachandose = Pose(V(0.14f, -0.2f, 0.1f), V(-0.06f, -0.3f, 0.2f), V(0.1f, 0f, -0.16f), V(-0.09f, 0f, 0.06f), caida: 0.24f, torsoX: 34f, cabezaX: -20f, mostrar: EnMano);
        static readonly PoseSoldado enRodillas = Pose(V(0.1f, -0.02f, 0.14f), V(-0.06f, 0.14f, 0.16f), V(0.15f, 0f, -0.36f), V(-0.12f, 0f, -0.14f), caida: 0.33f, torsoX: 62f, cabezaX: -46f, mostrar: EnMano);

        static readonly Clave[] cuerpoATierra =
        {
            new Clave(0f, fusilColgado),
            new Clave(0.08f, agachandose),
            new Clave(0.16f, enRodillas),
            new Clave(0.24f, Tumbado(GatilloTumbado, ApoyoTumbado)),
            new Clave(0.3f, Tumbado(V(0.12f, 0.19f, -0.04f), ApoyoTumbado, cabezaY: 10f)),
            new Clave(0.35f, Tumbado(V(0.13f, 0.1f, -0.05f), ApoyoTumbado, cabezaY: 10f)),
            new Clave(0.4f, Tumbado(V(0.08f, 0.11f, 0f), ApoyoTumbado)),
            new Clave(0.45f, Tumbado(GatilloTumbado, ApoyoTumbado)),
            new Clave(0.54f, Tumbado(GatilloTumbado, ApoyoTumbado, torsoX: 86f, cabezaX: -66f)),
            new Clave(0.62f, Tumbado(GatilloTumbado, ApoyoTumbado)),
            new Clave(0.71f, Tumbado(V(0.14f, 0.24f, 0.04f), V(0.04f, 0.33f, 0.04f), lado: 0.27f, cabezaY: -20f)),
            new Clave(0.79f, Tumbado(GatilloTumbado, ApoyoTumbado)),
            new Clave(0.87f, enRodillas),
            new Clave(0.94f, agachandose),
            new Clave(1f, fusilColgado),
        };

        // ---------------------------------------------------------------- PARALAJE: tres medidas a tres alturas
        static readonly Vector3 ExtremoD = V(0.24f, 0.13f, 0.11f), ExtremoI = V(-0.24f, 0.13f, 0.11f);
        static PoseSoldado Midiendo(float caida, float perilla, float cabezaX)
            => Pose(V(0.22f - 0.05f * Mathf.Abs(perilla), 0.13f + 0.04f * perilla, 0.11f + 0.05f * perilla),
                V(-0.22f + 0.05f * Mathf.Abs(perilla), 0.13f - 0.04f * perilla, 0.11f - 0.05f * perilla),
                V(0.045f, 0f, 0f), V(-0.045f, 0f, 0f), caida: caida, cabezaX: cabezaX);

        static readonly Clave[] medir =
        {
            new Clave(0f, Midiendo(0f, 0f, 0f)),
            new Clave(0.08f, Midiendo(0f, 1f, -5f)),
            new Clave(0.16f, Midiendo(0f, -1f, -5f)),
            new Clave(0.27f, Midiendo(0.12f, 0f, 0f)),
            new Clave(0.34f, Midiendo(0.12f, 1f, 2f)),
            new Clave(0.41f, Midiendo(0.12f, -1f, 2f)),
            new Clave(0.52f, Midiendo(0.26f, 0f, -8f)),
            new Clave(0.59f, Midiendo(0.26f, 1f, -8f)),
            new Clave(0.66f, Midiendo(0.26f, -1f, -8f)),
            new Clave(0.76f, Midiendo(0f, 0f, 0f)),
            new Clave(0.84f, Pose(V(0.22f, 0.32f, 0.1f), ExtremoI, V(0.045f, 0f, 0f), V(-0.045f, 0f, 0f), cabezaX: -6f)),
            new Clave(0.89f, Pose(V(0.2f, 0.27f, 0.17f), ExtremoI, V(0.045f, 0f, 0f), V(-0.045f, 0f, 0f), cabezaX: 3f)),
            new Clave(0.94f, Pose(V(0.22f, 0.32f, 0.1f), ExtremoI, V(0.045f, 0f, 0f), V(-0.045f, 0f, 0f), cabezaX: -6f)),
            new Clave(1f, Midiendo(0f, 0f, 0f)),
        };

        // ---------------------------------------------------------------- LECHUZA: estribera, cuerda, virote, tres pasos cruzados
        static PoseSoldado Acecho(Vector3 pd, Vector3 pi, float lado, float cabezaY, float caida = 0.2f)
            => Pose(V(0.1f, -0.15f, 0.2f), V(-0.01f, -0.14f, 0.28f), pd, pi, caida: caida, torsoX: 30f, cabezaX: -22f, cabezaY: cabezaY, lado: lado, mostrar: Virote);

        static readonly Clave[] tensar =
        {
            new Clave(0f, Acecho(V(0.09f, 0f, -0.07f), V(-0.09f, 0f, 0.08f), 0f, 0f, 0.14f)),
            new Clave(0.13f, Pose(V(0.08f, -0.08f, 0.24f), V(-0.08f, -0.08f, 0.24f), V(0.05f, 0.42f, 0.18f), V(-0.09f, 0f, 0f), torsoX: 8f, cabezaX: 14f)),
            new Clave(0.27f, Pose(V(0.06f, -0.36f, 0.17f), V(-0.06f, -0.36f, 0.17f), V(0.04f, 0.02f, 0.17f), V(-0.11f, 0f, -0.13f), caida: 0.14f, torsoX: 48f, cabezaX: 18f)),
            new Clave(0.38f, Pose(V(0.09f, -0.03f, 0.11f), V(-0.09f, -0.03f, 0.11f), V(0.04f, 0.02f, 0.17f), V(-0.11f, 0f, -0.13f), torsoX: -6f, cabezaX: -6f)),
            new Clave(0.45f, Pose(V(0.11f, -0.13f, 0.19f), V(-0.18f, -0.24f, -0.02f), V(0.09f, 0f, 0.02f), V(-0.09f, 0f, -0.02f), caida: 0.08f, torsoX: 16f, cabezaY: 48f)),
            new Clave(0.52f, Pose(V(0.11f, -0.13f, 0.19f), V(0.07f, -0.06f, 0.26f), V(0.09f, 0f, 0.02f), V(-0.09f, 0f, -0.02f), caida: 0.12f, torsoX: 24f, cabezaX: 16f, mostrar: Virote)),
            new Clave(0.58f, Acecho(V(0.11f, 0f, -0.05f), V(0.03f, 0.05f, 0.12f), 0.02f, -55f)),
            new Clave(0.63f, Acecho(V(0.11f, 0f, -0.05f), V(0.12f, 0f, 0.16f), 0.07f, -55f)),
            new Clave(0.69f, Acecho(V(-0.01f, 0.06f, 0.02f), V(0.07f, 0f, 0.13f), 0.04f, 50f)),
            new Clave(0.75f, Acecho(V(-0.14f, 0f, -0.1f), V(0.07f, 0f, 0.13f), -0.05f, 50f)),
            new Clave(0.81f, Acecho(V(-0.14f, 0f, -0.1f), V(-0.06f, 0.06f, 0.05f), -0.06f, -30f)),
            new Clave(0.87f, Acecho(V(-0.07f, 0f, -0.07f), V(-0.17f, 0f, 0.07f), -0.07f, -30f)),
            new Clave(0.93f, Acecho(V(0.05f, 0.06f, -0.08f), V(-0.12f, 0f, 0.08f), -0.02f, 35f, 0.17f)),
            new Clave(1f, Acecho(V(0.09f, 0f, -0.07f), V(-0.09f, 0f, 0.08f), 0f, 0f, 0.14f)),
        };

        // ---------------------------------------------------------------- CAIDA: colgado, golpe, rodada por el costado
        static PoseSoldado Colgado(float torsoZ, float tirD, float tirI)
            => Pose(V(0.14f, 0.34f - tirD, 0.03f), V(-0.14f, 0.34f - tirI, 0.03f), V(0.045f, 0f, 0.02f), V(-0.045f, 0f, 0.02f),
                torsoZ: torsoZ, cabezaX: -10f, mostrar: Velamen);

        // Hecho un ovillo para rodar (los brazos recogidos, la cabeza metida).
        static readonly PoseSoldado ovillo = Pose(V(0.06f, -0.04f, 0.16f), V(-0.06f, -0.04f, 0.16f), V(0.1f, 0f, 0.08f), V(-0.1f, 0f, -0.1f),
            caida: 0.24f, torsoX: 0f, cabezaX: 30f, cabeceo: 34f);

        // La rodada por el costado: el ovillo da una vuelta entera, inclinandose sobre un hombro y luego el otro.
        static void Rodar(ref PoseSoldado p, float s, float peso)
        {
            float giro = 360f * s, rad = giro * Mathf.Deg2Rad;
            p.giro = Mathf.DeltaAngle(0f, giro);
            p.rolido = 42f * Mathf.Sin(rad) * peso;
            var q = Quaternion.Euler(0f, giro, 0f);
            var d = q * p.pieD.pos; var i = q * p.pieI.pos;
            p.pieD.pos = new Vector3(d.x, 0.11f * peso * Mathf.Max(0f, Mathf.Sin(rad)), d.z);
            p.pieI.pos = new Vector3(i.x, 0.11f * peso * Mathf.Max(0f, -Mathf.Sin(rad)), i.z);
        }

        static readonly Clave[] aterrizar =
        {
            new Clave(0f, Colgado(0f, 0f, 0f)),
            new Clave(0.2f, Colgado(9f, 0f, 0.15f)),
            new Clave(0.4f, Colgado(-9f, 0.15f, 0f)),
            new Clave(0.5f, Pose(V(0.14f, 0.3f, 0.06f), V(-0.14f, 0.3f, 0.06f), V(0.05f, 0.05f, 0.09f), V(-0.05f, 0.05f, 0.09f), torsoX: 8f, cabezaX: 16f, mostrar: Velamen)),
            new Clave(0.62f, Pose(V(0.14f, -0.24f, 0.24f), V(-0.14f, -0.24f, 0.24f), V(0.08f, 0f, 0f), V(-0.08f, 0f, 0f), caida: 0.27f, torsoX: 40f, cabezaX: 10f)),
            new Clave(0.68f, ovillo),
            new Clave(0.9f, ovillo),
            new Clave(0.935f, Pose(V(0.14f, -0.14f, 0.2f), V(-0.14f, -0.26f, 0.05f), V(0.08f, 0f, 0.14f), V(-0.09f, 0.03f, -0.2f), caida: 0.22f, torsoX: 12f, cabezaX: -8f)),
            new Clave(1f, Colgado(0f, 0f, 0f)),
        };

        // ---------------------------------------------------------------- MEDUSA: brazada, patada alta, emerger, extender
        static PoseSoldado Nado(Vector3 manoD, Vector3 pieD, Vector3 pieI, float caida, float torsoX, float cabezaX)
            => Pose(manoD, V(-manoD.x, manoD.y, manoD.z), pieD, pieI, caida: caida, torsoX: torsoX, cabezaX: cabezaX);

        static readonly Vector3 QuietoD = V(0.1f, 0f, 0f), QuietoI = V(-0.1f, 0f, 0f);
        static readonly Clave[] salir =
        {
            new Clave(0f, Nado(V(0.22f, -0.2f, -0.1f), QuietoD, QuietoI, 0.24f, 34f, 10f)),
            new Clave(0.12f, Nado(V(0.08f, -0.02f, 0.3f), V(0.1f, 0.2f, 0.14f), QuietoI, 0.22f, 40f, 14f)),
            new Clave(0.24f, Nado(V(0.37f, 0.03f, 0.06f), QuietoD, V(-0.1f, 0.2f, 0.14f), 0.2f, 24f, 0f)),
            new Clave(0.36f, Nado(V(0.2f, -0.22f, -0.13f), V(0.1f, 0.24f, 0.12f), QuietoI, 0.18f, 12f, -6f)),
            new Clave(0.47f, Nado(V(0.3f, -0.05f, 0.14f), QuietoD, V(-0.1f, 0.24f, 0.12f), 0.12f, 2f, -16f)),
            new Clave(0.6f, Nado(V(0.3f, 0.26f, -0.02f), QuietoD, QuietoI, 0f, -26f, -28f)),
            new Clave(0.72f, Pose(V(0.05f, 0.19f, 0.1f), V(-0.2f, -0.2f, 0.08f), QuietoD, QuietoI, torsoX: -10f, cabezaX: -12f)),
            new Clave(0.84f, Pose(V(0.07f, 0.0f, 0.34f), V(-0.01f, -0.01f, 0.28f), V(0.11f, 0f, -0.14f), V(-0.11f, 0f, 0.16f), caida: 0.08f, torsoX: 10f)),
            new Clave(0.92f, Pose(V(0.07f, 0.0f, 0.35f), V(-0.01f, -0.01f, 0.29f), V(0.11f, 0f, -0.14f), V(-0.11f, 0f, 0.16f), caida: 0.08f, torsoX: 12f, torsoY: 25f, cabezaY: 30f)),
            new Clave(1f, Nado(V(0.22f, -0.2f, -0.1f), QuietoD, QuietoI, 0.24f, 34f, 10f)),
        };

        // ---------------------------------------------------------------- como lo llevan
        public override void Porte(FichaDeSoldado f, float t, float metros, ref PoseSoldado p)
        {
            switch (f.Id)
            {
                case "recon-01":   // el cayado en la izquierda
                    p.manoI.Poner(CayadoMano.x, CayadoMano.y, CayadoMano.z);
                    p.mostrar |= Cayado;
                    break;
                case "recon-02":   // fusil a lo largo del cuerpo, encorvado bajo la capa
                    p.manoD.Poner(0.15f, -0.22f, 0.04f); p.manoI.Poner(0.02f, -0.19f, 0.15f);
                    p.caida += 0.12f; p.torsoX += 8f; p.cabezaX += -26f; p.mostrar |= EnMano;
                    break;
                case "recon-03":   // las dos manos en los extremos de la barra, codos como alas
                    p.manoD.Poner(ExtremoD.x, ExtremoD.y, ExtremoD.z); p.manoI.Poner(ExtremoI.x, ExtremoI.y, ExtremoI.z);
                    p.cabezaX += 14f;
                    break;
                case "recon-04":   // ballesta baja, en cuclillas
                    p.manoD.Poner(0.1f, -0.2f, 0.18f); p.manoI.Poner(-0.01f, -0.19f, 0.27f);
                    p.caida += 0.11f; p.torsoX += 10f; p.cabezaX += -18f; p.mostrar |= Virote;
                    break;
                case "recon-05":   // una mano en la banda del arnes, subfusil cruzado sobre la reserva
                    p.manoD.Poner(0.09f, -0.13f, 0.19f); p.manoI.Poner(-0.11f, 0.1f, 0.12f);
                    break;
                case "recon-06":   // arpon en horizontal a la altura del pecho
                    p.manoD.Poner(0.12f, -0.09f, 0.13f); p.manoI.Poner(-0.01f, -0.08f, 0.28f);
                    p.torsoX += 8f;
                    break;
            }
        }

        public override float DuracionPropio(FichaDeSoldado f)
        {
            switch (f.Id)
            {
                case "recon-01": return 3.4f; case "recon-02": return 4.0f; case "recon-03": return 3.0f;
                case "recon-04": return 2.4f; case "recon-05": return 3.6f; default: return 3.6f;
            }
        }

        public override void Propio(FichaDeSoldado f, float t, ref PoseSoldado p)
        {
            float u = Mathf.Repeat(t / DuracionPropio(f), 1f);
            switch (f.Id)
            {
                case "recon-01": p = Seguir(leer, u); break;
                case "recon-02": p = Seguir(cuerpoATierra, u); break;
                case "recon-03": p = Seguir(medir, u); break;
                case "recon-04": p = Seguir(tensar, u); break;
                case "recon-05":
                    p = Seguir(aterrizar, u);
                    if (u > 0.63f && u < 0.92f)
                        Rodar(ref p, PoseSoldado.Tramo(u, 0.64f, 0.91f), PoseSoldado.Tramo(u, 0.63f, 0.68f) - PoseSoldado.Tramo(u, 0.87f, 0.92f));
                    break;
                case "recon-06": p = Seguir(salir, u); break;
            }
        }

        public override void Atacar(FichaDeSoldado f, float t, ref PoseSoldado p)
        {
            float subir = PoseSoldado.Suave(t / Mathf.Max(0.1f, f.Aviso));
            float golpe = t > f.Aviso ? Mathf.Max(0f, PoseSoldado.Onda(t - f.Aviso, 4f)) * Mathf.Clamp01((DuracionAtaque(f) - t) * 4f) : 0f;
            switch (f.Id)
            {
                case "recon-01":   // no dispara: tiende el cayado hacia lo que encontro
                    p.manoI.Poner(-0.17f, 0.01f, 0.25f, subir); p.manoD.Poner(0.18f, -0.2f, -0.06f, subir);
                    p.torsoX += 7f * subir; p.cabezaX += -6f * subir;
                    p.pieD.Poner(0.08f, 0f, -0.14f, subir); p.pieI.Poner(-0.09f, 0f, 0.14f, subir);
                    p.mostrar |= subir > 0.4f ? Senalando : Cayado;
                    break;
                case "recon-02":   // de pie -> tendido apuntando; culatazo al tirar
                {
                    float k = PoseSoldado.Suave(t / f.Aviso);
                    PoseSoldado q = k < 0.5f ? PoseSoldado.Mezcla(fusilColgado, enRodillas, k * 2f)
                        : PoseSoldado.Mezcla(enRodillas, Tumbado(GatilloTumbado, ApoyoTumbado), k * 2f - 1f);
                    q.manoD.pos.y -= 0.035f * golpe; q.manoI.pos.y -= 0.02f * golpe; q.torsoX -= 6f * golpe;
                    p = q;
                    break;
                }
                case "recon-03":   // acorralado: subfusil desde la cadera
                    p.manoD.Poner(0.11f, -0.17f, 0.16f - 0.03f * golpe, subir); p.manoI.Poner(-0.02f, -0.16f, 0.24f - 0.03f * golpe, subir);
                    p.torsoY += 12f * subir;
                    break;
                case "recon-04":   // ballesta a los ojos, muy quieto
                    p.manoD.Poner(0.07f, 0.04f, 0.17f - 0.04f * golpe, subir); p.manoI.Poner(0.02f, 0.02f, 0.29f - 0.02f * golpe, subir);
                    p.caida += 0.1f * subir; p.torsoY += 24f * subir; p.cabezaY += -20f * subir;
                    p.pieD.Poner(0.11f, 0f, -0.15f, subir); p.pieI.Poner(-0.07f, 0f, 0.13f, subir);
                    p.mostrar |= t < f.Aviso ? Virote : 0u;
                    break;
                case "recon-05":   // vacia el subfusil a dos manos, agachado y sacudido
                    p.manoD.Poner(0.08f, -0.08f, 0.18f - 0.03f * golpe, subir); p.manoI.Poner(0.02f, -0.1f, 0.25f - 0.03f * golpe, subir);
                    p.caida += 0.13f * subir; p.torsoX += 14f * subir - 7f * golpe;
                    p.pieD.Poner(0.13f, 0f, -0.08f, subir); p.pieI.Poner(-0.13f, 0f, 0.09f, subir);
                    break;
                case "recon-06":   // arpon: lo recoge y lo extiende de golpe
                {
                    float lanza = PoseSoldado.Tramo(t, f.Aviso * 0.75f, f.Aviso);
                    p.manoD.Poner(0.12f, -0.05f, 0.06f + 0.24f * lanza - 0.05f * golpe, subir);
                    p.manoI.Poner(-0.01f, -0.05f, 0.24f + 0.08f * lanza, subir);
                    p.torsoX += -8f * subir + 24f * lanza; p.caida += 0.06f * subir;
                    p.pieD.Poner(0.11f, 0f, -0.14f, subir); p.pieI.Poner(-0.11f, 0f, 0.15f, subir);
                    break;
                }
            }
        }
    }
}
