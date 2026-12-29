using UnityEngine;

namespace SP.Tropa.Tipos
{
    using static Hueso;
    using static Tinta;

    // Lo que cada tipo lleva encima del soldado original, sin cambiarle el cuerpo. Medidas en fracciones del alto, desde el hueso.
    static class PiezasDeEquipo
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public static void Armar(ClaseDeTropa clase, ConstructorDeEquipo e)
        {
            switch (clase)
            {
                // ---------------------------------------------------------------- apoyo
                case ClaseDeTropa.AmetralladorPesado:   // tripode plegado a la espalda y tambor de cinta
                    e.Barra(Pecho, V(0f, 0.02f, -0.12f), V(-0.2f, 0.3f, -0.2f), 0.018f, GrisOscuro);
                    e.Barra(Pecho, V(0f, 0.02f, -0.12f), V(0.2f, 0.3f, -0.2f), 0.018f, GrisOscuro);
                    e.Barra(Pecho, V(0f, 0.02f, -0.12f), V(0f, -0.36f, -0.24f), 0.018f, GrisOscuro);
                    e.Cilindro(Cadera, 0.085f, 0.09f, V(-0.16f, 0f, 0.02f), OlivaOscuro, V(0f, 0f, 90f));
                    break;
                case ClaseDeTropa.Morterista:   // tubo en diagonal, placa base y granadas al pecho
                    e.Cilindro(Pecho, 0.065f, 0.62f, V(0.02f, 0.08f, -0.19f), OlivaOscuro, V(0f, 0f, 38f));
                    e.Cilindro(Pecho, 0.075f, 0.05f, V(-0.17f, 0.33f, -0.19f), GrisOscuro, V(0f, 0f, 38f));
                    e.Cilindro(Cadera, 0.17f, 0.04f, V(0f, 0.04f, -0.14f), Metal, V(90f, 0f, 0f), 10);
                    for (int i = -1; i <= 1; i++) e.Cilindro(Pecho, 0.024f, 0.09f, V(i * 0.065f, -0.07f, 0.12f), Laton);
                    break;
                case ClaseDeTropa.Antitanque:   // dos cohetes de repuesto parados a la espalda
                    for (int s = -1; s <= 1; s += 2)
                    {
                        e.Cilindro(Pecho, 0.035f, 0.3f, V(s * 0.09f, 0.16f, -0.17f), GrisOscuro, V(0f, 0f, s * -8f));
                        e.Cono(Pecho, 0.052f, 0f, 0.12f, V(s * 0.12f, 0.37f, -0.17f), Rojo, V(0f, 0f, s * -8f));
                    }
                    e.Caja(Cabeza, 0.16f, 0.07f, 0.17f, V(0f, 0.09f, -0.01f), Caqui, default, 0.03f);
                    break;
                case ClaseDeTropa.GranaderoRotativo:   // bandolera de granadas cruzada y morral ancho
                    for (int i = 0; i < 6; i++) e.Cilindro(Pecho, 0.027f, 0.06f, V(-0.13f + i * 0.052f, 0.09f - i * 0.045f, 0.125f), Verde, V(0f, 0f, 40f));
                    e.Caja(Cadera, 0.34f, 0.1f, 0.09f, V(0f, -0.02f, -0.12f), OlivaOscuro);
                    e.Esfera(Cabeza, 0.11f, V(0f, 0.08f, 0f), OlivaOscuro);
                    break;
                case ClaseDeTropa.ObservadorDeArtilleria:   // radio con antena larga y prismaticos
                    e.Caja(Pecho, 0.2f, 0.24f, 0.1f, V(0f, 0.02f, -0.16f), Violeta);
                    e.Barra(Pecho, V(0.08f, 0.12f, -0.16f), V(0.12f, 0.75f, -0.2f), 0.008f, Negro);
                    for (int s = -1; s <= 1; s += 2) e.Cilindro(Pecho, 0.03f, 0.1f, V(s * 0.035f, -0.03f, 0.14f), Negro, V(90f, 0f, 0f));
                    break;

                // ---------------------------------------------------------------- asalto
                case ClaseDeTropa.FusileroDeSalto:   // manta enrollada atravesada
                    e.Cilindro(Pecho, 0.062f, 0.6f, V(0f, 0.06f, -0.13f), Lona, V(0f, 0f, 90f), 10);
                    e.Cilindro(Pecho, 0.068f, 0.035f, V(-0.17f, 0.06f, -0.13f), Cuero, V(0f, 0f, 90f), 10);
                    e.Cilindro(Pecho, 0.068f, 0.035f, V(0.17f, 0.06f, -0.13f), Cuero, V(0f, 0f, 90f), 10);
                    break;
                case ClaseDeTropa.GranaderoDeMano:   // abanico de granadas de palo tras la nuca y dos morrales
                    e.Esfera(Cadera, 0.11f, V(-0.18f, -0.05f, -0.02f), Caqui);
                    e.Esfera(Cadera, 0.11f, V(0.18f, -0.05f, -0.02f), Caqui);
                    for (int i = -2; i <= 2; i++)
                    {
                        var dir = Quaternion.Euler(0f, 0f, -i * 30f) * Vector3.up; var a = V(0f, 0.05f, -0.16f);
                        e.Barra(Pecho, a, a + dir * 0.3f, 0.012f, Madera);
                        e.Cilindro(Pecho, 0.035f, 0.085f, a + dir * 0.32f, OlivaOscuro, V(0f, 0f, -i * 30f));
                    }
                    break;
                case ClaseDeTropa.Brechero:   // ariete atravesado tras la cintura y visera
                    e.Cilindro(Cadera, 0.055f, 0.62f, V(0f, 0.04f, -0.16f), Gris, V(0f, 0f, 90f), 10);
                    e.Cilindro(Cadera, 0.075f, 0.06f, V(0.33f, 0.04f, -0.16f), Negro, V(0f, 0f, 90f), 10);
                    e.Cilindro(Cadera, 0.075f, 0.06f, V(-0.33f, 0.04f, -0.16f), Negro, V(0f, 0f, 90f), 10);
                    e.Caja(Cabeza, 0.19f, 0.11f, 0.02f, V(0f, 0.04f, 0.12f), Celeste);
                    break;
                case ClaseDeTropa.TiradorDesignado:   // horquilla de tiro a la espalda y capucha
                    e.Cono(Cabeza, 0.105f, 0f, 0.2f, V(0f, 0.16f, -0.02f), Verde, V(-14f, 0f, 0f));
                    e.Barra(Pecho, V(-0.1f, -0.35f, -0.16f), V(0.06f, 0.3f, -0.16f), 0.015f, Madera);
                    e.Barra(Pecho, V(0.06f, 0.3f, -0.16f), V(0.0f, 0.44f, -0.16f), 0.013f, Madera);
                    e.Barra(Pecho, V(0.06f, 0.3f, -0.16f), V(0.16f, 0.41f, -0.16f), 0.013f, Madera);
                    break;
                case ClaseDeTropa.AmetralladorLigero:   // cintas en lazos hasta las rodillas
                    for (int s = -1; s <= 1; s += 2)
                    {
                        Lazo(e, V(s * 0.11f, 0.06f, 0.1f), V(s * 0.22f, -0.26f, 0.12f), V(s * 0.26f, -0.5f, 0.06f), V(s * 0.08f, -0.3f, 0.15f));
                        Lazo(e, V(s * 0.11f, 0.06f, -0.12f), V(s * 0.2f, -0.26f, -0.17f), V(s * 0.22f, -0.5f, -0.15f), V(s * 0.04f, -0.3f, -0.15f));
                    }
                    e.Caja(Cadera, 0.14f, 0.15f, 0.14f, V(-0.2f, 0.02f, 0.02f), OlivaOscuro);
                    break;
                case ClaseDeTropa.LanzacohetesMultiple:   // cajon de cuatro bocas a la espalda y deflectoras
                    e.Caja(Pecho, 0.2f, 0.42f, 0.2f, V(0f, 0.1f, -0.24f), Rojo);
                    for (int i = 0; i < 4; i++) e.Cilindro(Pecho, 0.04f, 0.03f, V(i % 2 == 0 ? -0.05f : 0.05f, 0.32f, -0.24f + (i < 2 ? -0.05f : 0.05f)), Negro);
                    for (int s = -1; s <= 1; s += 2) e.Cilindro(Cabeza, 0.066f, 0.05f, V(s * 0.1f, 0.03f, 0f), Naranja, V(0f, 0f, 90f), 10);
                    break;

                // ---------------------------------------------------------------- reconocimiento
                case ClaseDeTropa.Rastreador:   // sombrero de ala muy ancha
                    e.Cilindro(Cabeza, 0.24f, 0.014f, V(0f, 0.085f, 0f), Caqui, default, 14);
                    e.Cono(Cabeza, 0.09f, 0.06f, 0.08f, V(0f, 0.13f, 0f), Caqui, default, 10);
                    e.Caja(Cadera, 0.11f, 0.12f, 0.07f, V(0.16f, -0.04f, -0.03f), Cuero);
                    break;
                case ClaseDeTropa.TiradorDeNido:   // monticulo de ramas sobre la espalda y tiras hasta las pantorrillas
                    e.Esfera(Pecho, 0.14f, V(-0.05f, 0.13f, -0.17f), OlivaOscuro);
                    e.Esfera(Pecho, 0.1f, V(0.1f, 0.05f, -0.16f), Oliva);
                    for (int i = 0; i < 7; i++)
                        e.Cono(Pecho, 0.028f, 0f, 0.2f + (i % 3) * 0.05f, V(-0.19f + i * 0.055f, 0.27f + (i % 2) * 0.06f - i * 0.012f, -0.2f), i % 2 == 0 ? Oliva : Marron, V(-35f, 0f, 28f - i * 10f), 5);
                    for (int i = 0; i < 6; i++) e.Caja(Cadera, 0.035f, 0.33f - (i % 3) * 0.04f, 0.014f, V((-0.17f + i * 0.068f) * 1.1f, -0.19f, -0.14f), i % 2 == 0 ? Oliva : Caqui, V(10f, 0f, (-0.17f + i * 0.068f) * 35f));
                    break;
                case ClaseDeTropa.Telemetrista:   // telemetro de coincidencia: un tubo ancho delante de los ojos
                    e.Cilindro(Cabeza, 0.02f, 0.58f, V(0f, 0.045f, 0.13f), Gris, V(0f, 0f, 90f));
                    for (int s = -1; s <= 1; s += 2) e.Cilindro(Cabeza, 0.048f, 0.11f, V(s * 0.3f, 0.045f, 0.14f), Gris, V(90f, 0f, 0f), 10);
                    for (int i = -1; i <= 1; i++) e.Barra(Pecho, V(i * 0.012f, 0.05f, -0.14f), V(i * 0.13f, -0.3f, -0.22f), 0.014f, Madera);
                    break;
                case ClaseDeTropa.ComandoNocturno:   // cuatro tubos de vision nocturna y carcaj
                    for (int i = 0; i < 4; i++) e.Cilindro(Cabeza, 0.024f, 0.12f, V(-0.075f + i * 0.05f, 0.055f, 0.15f), Negro, V(90f, 0f, 0f));
                    e.Esfera(Cabeza, 0.095f, V(0f, 0.075f, -0.015f), Negro);
                    e.Caja(Cadera, 0.09f, 0.2f, 0.11f, V(0.18f, -0.09f, -0.02f), GrisOscuro);
                    break;
                case ClaseDeTropa.Paracaidista:   // paracaidas alto a la espalda y reserva en la barriga
                    e.Caja(Pecho, 0.27f, 0.29f, 0.15f, V(0f, 0.04f, -0.17f), OlivaOscuro, default, 0.05f);
                    e.Caja(Pecho, 0.21f, 0.06f, 0.11f, V(0f, 0.21f, -0.16f), Naranja, default, 0.02f);
                    e.Caja(Cadera, 0.23f, 0.13f, 0.12f, V(0f, 0.09f, 0.15f), Desierto, default, 0.04f);
                    break;
                case ClaseDeTropa.Machetero:   // abanico de hojas de palma a la espalda y vincha
                    for (int i = -3; i <= 3; i++)
                    {
                        float ang = i * 25f * Mathf.Deg2Rad;
                        var punta = V(Mathf.Sin(ang) * 0.42f, 0.02f + Mathf.Cos(ang) * 0.34f, -0.19f - Mathf.Abs(i) * 0.008f);
                        e.Barra(Pecho, V(0f, 0.02f, -0.14f), punta, 0.01f, Marron);
                        e.Caja(Pecho, 0.075f, 0.24f, 0.012f, Vector3.Lerp(V(0f, 0.02f, -0.14f), punta, 0.65f), i % 2 == 0 ? Verde : Oliva, V(0f, 0f, -i * 25f));
                    }
                    e.Cilindro(Cabeza, 0.1f, 0.025f, V(0f, 0.075f, 0f), Rojo);
                    break;

                // ---------------------------------------------------------------- ingenieros
                case ClaseDeTropa.Minador:   // seis minas apiladas en una parihuela
                    e.Barra(Pecho, V(-0.05f, -0.33f, -0.12f), V(-0.05f, 0.5f, -0.14f), 0.012f, Madera);
                    e.Barra(Pecho, V(0.05f, -0.33f, -0.12f), V(0.05f, 0.5f, -0.14f), 0.012f, Madera);
                    for (int i = 0; i < 6; i++)
                    {
                        e.Cilindro(Pecho, 0.069f, 0.055f, V(0f, -0.27f + i * 0.14f, -0.175f), (i & 1) == 0 ? Oliva : OlivaOscuro, V(90f, 0f, 0f), 10);
                        e.Cilindro(Pecho, 0.022f, 0.025f, V(0f, -0.27f + i * 0.14f, -0.21f), Amarillo, V(90f, 0f, 0f), 6);
                    }
                    break;
                case ClaseDeTropa.Desminador:   // peto amarillo, visor curvo y plato detector a la espalda
                    e.Caja(Pecho, 0.25f, 0.24f, 0.05f, V(0f, -0.04f, 0.13f), Amarillo, default, 0.02f);
                    e.Caja(Cadera, 0.27f, 0.2f, 0.04f, V(0f, -0.06f, 0.13f), Amarillo);
                    e.Caja(Cabeza, 0.17f, 0.15f, 0.014f, V(0f, 0.025f, 0.14f), Celeste);
                    e.Barra(Pecho, V(0.1f, -0.3f, -0.15f), V(-0.12f, 0.3f, -0.16f), 0.014f, Metal);
                    e.Cilindro(Pecho, 0.12f, 0.02f, V(-0.15f, 0.38f, -0.16f), Negro, V(90f, 0f, 0f), 12);
                    break;
                case ClaseDeTropa.Demoledor:   // carrete de cable contra la espalda y cargas en la cintura
                    e.Cilindro(Pecho, 0.22f, 0.03f, V(0f, -0.02f, -0.15f), Naranja, V(90f, 0f, 0f), 14);
                    e.Cilindro(Pecho, 0.17f, 0.065f, V(0f, -0.02f, -0.18f), Negro, V(90f, 0f, 0f), 14);
                    e.Cilindro(Pecho, 0.22f, 0.02f, V(0f, -0.02f, -0.22f), Naranja, V(90f, 0f, 0f), 14);
                    for (int i = -1; i <= 1; i++) e.Caja(Cadera, 0.055f, 0.09f, 0.05f, V(i * 0.07f, -0.01f, 0.13f), Rojo);
                    break;
                case ClaseDeTropa.Fortificador:   // yugo con dos pilas de sacos
                    e.Caja(Pecho, 0.64f, 0.035f, 0.06f, V(0f, 0.1f, -0.08f), Madera);
                    for (int s = -1; s <= 1; s += 2)
                        for (int i = 0; i < 3; i++)
                            e.Caja(Pecho, 0.22f, 0.098f, 0.2f, V(s * 0.29f, 0.165f + i * 0.104f, -0.06f), (i & 1) == 0 ? Desierto : Caqui, V(0f, s * (i * 9f - 6f), s * 4f), 0.035f);
                    break;
                case ClaseDeTropa.Mecanico:   // llave enorme a la espalda y careta de soldar levantada
                    e.Barra(Pecho, V(-0.12f, -0.25f, -0.15f), V(0.12f, 0.25f, -0.16f), 0.026f, Metal);
                    e.Caja(Pecho, 0.13f, 0.05f, 0.05f, V(0.15f, 0.31f, -0.16f), Metal, V(0f, 0f, -25f));
                    e.Caja(Pecho, 0.05f, 0.13f, 0.05f, V(0.2f, 0.36f, -0.16f), Metal, V(0f, 0f, -25f));
                    e.Caja(Cabeza, 0.18f, 0.15f, 0.022f, V(0f, 0.16f, 0.085f), GrisOscuro, V(-38f, 0f, 0f), 0.01f);
                    e.Caja(Cadera, 0.1f, 0.13f, 0.18f, V(-0.19f, -0.04f, 0f), Azul);
                    break;
                case ClaseDeTropa.Lanzallamas:   // tres tanques en triangulo y capucha
                    e.Esfera(Pecho, 0.125f, V(-0.14f, -0.09f, -0.2f), Rojo);
                    e.Esfera(Pecho, 0.125f, V(0.14f, -0.09f, -0.2f), Rojo);
                    e.Esfera(Pecho, 0.125f, V(0f, 0.13f, -0.2f), Naranja);
                    e.Cilindro(Cabeza, 0.108f, 0.21f, V(0f, 0.035f, 0f), Lona, default, 10);
                    e.Caja(Cabeza, 0.12f, 0.045f, 0.02f, V(0f, 0.04f, 0.108f), Negro);
                    break;

                // ---------------------------------------------------------------- sanidad y abastecimiento
                case ClaseDeTropa.Paramedico:   // mochila con alas y percha de suero sobre la cabeza
                    e.Caja(Pecho, 0.22f, 0.24f, 0.15f, V(0f, -0.02f, -0.19f), Blanco);
                    e.Caja(Pecho, 0.035f, 0.13f, 0.01f, V(0f, -0.02f, -0.27f), Rojo);
                    e.Caja(Pecho, 0.13f, 0.035f, 0.01f, V(0f, -0.02f, -0.27f), Rojo);
                    e.Barra(Pecho, V(0f, 0.05f, -0.22f), V(0f, 0.62f, -0.17f), 0.011f, Metal);
                    e.Barra(Pecho, V(-0.09f, 0.57f, -0.17f), V(0.09f, 0.57f, -0.17f), 0.009f, Metal);
                    for (int s = -1; s <= 1; s += 2) e.Caja(Pecho, 0.06f, 0.1f, 0.035f, V(s * 0.065f, 0.48f, -0.16f), s < 0 ? Rojo : Celeste);
                    break;
                case ClaseDeTropa.Camillero:   // camilla de varas arrastrando detras
                    for (int s = -1; s <= 1; s += 2) e.Barra(Pecho, V(s * 0.13f, 0.12f, -0.02f), V(s * 0.22f, -0.55f, -0.62f), 0.018f, Madera);
                    for (int i = 0; i < 6; i++) { float k = i / 6f; e.Caja(Pecho, 0.26f + 0.16f * k, 0.014f, 0.125f, V(0f, -0.1f - 0.4f * k, -0.18f - 0.4f * k), i == 3 ? Rojo : Lona, V(42f, 0f, 0f)); }
                    break;
                case ClaseDeTropa.Municionero:   // balancin con dos cajones
                    e.Barra(Pecho, V(-0.52f, 0.13f, -0.1f), V(0.52f, 0.13f, -0.1f), 0.022f, Madera);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        e.Barra(Pecho, V(s * 0.49f, 0.13f, -0.1f), V(s * 0.49f, -0.34f, -0.1f), 0.009f, GrisOscuro);
                        e.Caja(Pecho, 0.17f, 0.15f, 0.24f, V(s * 0.485f, -0.41f, -0.1f), OlivaOscuro);
                        e.Caja(Pecho, 0.175f, 0.03f, 0.245f, V(s * 0.485f, -0.38f, -0.1f), Amarillo);
                    }
                    break;
                case ClaseDeTropa.Radiooperador:   // antena de cuadro en rombo sobre la cabeza
                    e.Barra(Pecho, V(0f, 0f, -0.15f), V(0f, 0.3f, -0.13f), 0.012f, Metal);
                    e.Barra(Pecho, V(0f, 0.3f, -0.13f), V(-0.31f, 0.61f, -0.13f), 0.013f, Laton);
                    e.Barra(Pecho, V(-0.31f, 0.61f, -0.13f), V(0f, 0.92f, -0.13f), 0.013f, Laton);
                    e.Barra(Pecho, V(0f, 0.92f, -0.13f), V(0.31f, 0.61f, -0.13f), 0.013f, Laton);
                    e.Barra(Pecho, V(0.31f, 0.61f, -0.13f), V(0f, 0.3f, -0.13f), 0.013f, Laton);
                    e.Caja(Cadera, 0.22f, 0.15f, 0.11f, V(0f, 0.03f, -0.15f), Violeta);
                    for (int s = -1; s <= 1; s += 2) e.Cilindro(Cabeza, 0.052f, 0.05f, V(s * 0.095f, 0.04f, 0f), Negro, V(0f, 0f, 90f));
                    break;
                case ClaseDeTropa.Abastecedor:   // torre de bultos con una manta arriba
                    e.Caja(Pecho, 0.25f, 0.15f, 0.17f, V(0f, -0.1f, -0.23f), Caqui, default, 0.03f);
                    e.Caja(Pecho, 0.22f, 0.14f, 0.16f, V(0.01f, 0.05f, -0.23f), Marron, V(0f, 8f, 0f), 0.03f);
                    e.Caja(Pecho, 0.2f, 0.13f, 0.15f, V(-0.01f, 0.19f, -0.22f), Desierto, V(0f, -6f, 0f), 0.03f);
                    e.Caja(Pecho, 0.68f, 0.035f, 0.14f, V(0f, 0.34f, -0.2f), Madera);
                    e.Cilindro(Pecho, 0.065f, 0.4f, V(0f, 0.42f, -0.2f), Verde, V(0f, 0f, 90f), 10);
                    break;

                // ---------------------------------------------------------------- mando
                case ClaseDeTropa.Teniente:   // capa corta y gorra de plato
                    e.Caja(Pecho, 0.22f, 0.34f, 0.016f, V(-0.06f, -0.03f, -0.18f), Rojo, V(14f, 0f, 0f));
                    e.Caja(Pecho, 0.27f, 0.3f, 0.016f, V(-0.06f, -0.32f, -0.28f), Rojo, V(22f, 0f, -5f));
                    e.Cilindro(Cabeza, 0.085f, 0.05f, V(0f, 0.105f, 0f), Azul, default, 10);
                    e.Cilindro(Cabeza, 0.15f, 0.025f, V(0f, 0.145f, 0f), Azul, default, 10);
                    break;
                case ClaseDeTropa.Sargento:   // sombrero de ala plana y megafono a la cintura
                    e.Cilindro(Cabeza, 0.17f, 0.014f, V(0f, 0.11f, 0f), Marron, default, 12);
                    e.Cono(Cabeza, 0.085f, 0.045f, 0.09f, V(0f, 0.16f, 0f), Marron);
                    e.Cono(Cadera, 0.03f, 0.1f, 0.22f, V(-0.2f, -0.06f, 0.05f), Blanco, V(115f, 0f, 0f), 10);
                    break;
                case ClaseDeTropa.Abanderado:   // asta con pano enorme sobre la cabeza
                    e.Barra(Pecho, V(-0.16f, -0.3f, -0.15f), V(-0.16f, 1.02f, -0.15f), 0.015f, Madera);
                    e.Cono(Pecho, 0.035f, 0f, 0.09f, V(-0.16f, 1.06f, -0.15f), Laton);
                    e.Caja(Pecho, 0.4f, 0.42f, 0.012f, V(-0.37f, 0.79f, -0.15f), Rojo, default, 0.002f);
                    e.Caja(Pecho, 0.3f, 0.42f, 0.012f, V(-0.7f, 0.76f, -0.18f), Amarillo, V(0f, -10f, -5f), 0.002f);
                    break;
                case ClaseDeTropa.PoliciaMilitar:   // casco blanco con banda, correajes y porra
                    e.Esfera(Cabeza, 0.125f, V(0f, 0.08f, 0f), Blanco);
                    e.Cilindro(Cabeza, 0.13f, 0.03f, V(0f, 0.085f, 0f), Azul, default, 10);
                    e.Caja(Pecho, 0.04f, 0.34f, 0.02f, V(0f, -0.04f, 0.14f), Blanco, V(0f, 0f, 36f));
                    e.Caja(Pecho, 0.04f, 0.34f, 0.02f, V(0f, -0.04f, -0.14f), Blanco, V(0f, 0f, -36f));
                    e.Cilindro(Cadera, 0.026f, 0.36f, V(-0.18f, -0.16f, -0.03f), Negro, V(14f, 0f, -8f));
                    break;
                case ClaseDeTropa.Mensajero:   // dos ruedas de bicicleta plegadas a la espalda y bolsa de correo
                    Rueda(e, V(0f, 0.38f, -0.19f), 0.17f); Rueda(e, V(0f, -0.2f, -0.21f), 0.17f);
                    e.Barra(Pecho, V(0f, -0.2f, -0.21f), V(0f, 0.38f, -0.19f), 0.016f, Celeste);
                    e.Caja(Cadera, 0.11f, 0.14f, 0.2f, V(-0.19f, -0.04f, 0.03f), Cuero, default, 0.02f);
                    break;
                case ClaseDeTropa.OperadorDeDron:   // gafas cerradas y mochila con antenas en V
                    e.Caja(Cabeza, 0.17f, 0.07f, 0.07f, V(0f, 0.055f, 0.105f), Negro, default, 0.012f);
                    e.Caja(Pecho, 0.2f, 0.16f, 0.1f, V(0f, -0.04f, -0.17f), Verde);
                    e.Barra(Pecho, V(-0.06f, 0.03f, -0.17f), V(-0.2f, 0.42f, -0.2f), 0.009f, Metal);
                    e.Barra(Pecho, V(0.06f, 0.03f, -0.17f), V(0.2f, 0.42f, -0.2f), 0.009f, Metal);
                    e.Caja(Pecho, 0.17f, 0.08f, 0.05f, V(0f, -0.18f, 0.16f), GrisOscuro, default, 0.012f);
                    break;

                // ---------------------------------------------------------------- especiales
                case ClaseDeTropa.EscuderoDePaves:   // paves: cinco tablas en curva, de la coronilla a los tobillos
                    for (int i = -2; i <= 2; i++) e.Caja(Pecho, 0.13f, 0.86f, 0.02f, V(i * 0.118f, -0.15f, 0.36f - Mathf.Abs(i) * 0.035f), i % 2 == 0 ? Gris : GrisOscuro, V(0f, i * 17f, 0f));
                    e.Cono(Pecho, 0.07f, 0.02f, 0.06f, V(0f, -0.12f, 0.39f), Laton, V(90f, 0f, 0f));
                    break;
                case ClaseDeTropa.GuiaDePerro:   // rollo de correa y morral de premios
                    e.Cilindro(Cadera, 0.08f, 0.04f, V(-0.18f, -0.02f, 0f), Cuero, V(0f, 0f, 90f), 12);
                    e.Cilindro(Cadera, 0.03f, 0.05f, V(-0.18f, -0.02f, 0f), Rojo, V(0f, 0f, 90f), 12);
                    e.Caja(Cadera, 0.05f, 0.13f, 0.08f, V(0.17f, -0.06f, 0.01f), Cuero);
                    e.Caja(Cabeza, 0.16f, 0.05f, 0.17f, V(0f, 0.095f, -0.01f), Marron, default, 0.02f);
                    e.Caja(Cabeza, 0.12f, 0.015f, 0.09f, V(0f, 0.08f, 0.12f), Marron);
                    break;
                case ClaseDeTropa.Descontaminador:   // capucha amarilla con trompa y tanque blanco
                    e.Esfera(Cabeza, 0.125f, V(0f, 0.06f, -0.01f), Amarillo);
                    e.Caja(Cabeza, 0.13f, 0.055f, 0.03f, V(0f, 0.075f, 0.11f), Celeste);
                    e.Cono(Cabeza, 0.05f, 0.028f, 0.09f, V(0f, 0.01f, 0.14f), Negro, V(115f, 0f, 0f));
                    e.Cilindro(Pecho, 0.085f, 0.3f, V(0f, -0.02f, -0.22f), Blanco, default, 10);
                    e.Cono(Pecho, 0.2f, 0.12f, 0.12f, V(0f, 0.05f, 0f), Amarillo, default, 10);
                    break;
                case ClaseDeTropa.CazadorDeTanques:   // pertiga con carga hueca cruzada a la espalda
                    e.Cilindro(Pecho, 0.017f, 1.1f, V(0f, 0.05f, -0.16f), Madera, V(0f, 0f, -52f), 6);
                    e.Cono(Pecho, 0.03f, 0.1f, 0.18f, V(0.46f, 0.41f, -0.16f), OlivaOscuro, V(0f, 0f, -52f), 8);
                    e.Cilindro(Pecho, 0.1f, 0.03f, V(0.54f, 0.47f, -0.16f), Laton, V(0f, 0f, -52f), 8);
                    e.Esfera(Cabeza, 0.1f, V(0f, 0.065f, 0f), Verde);
                    break;
                case ClaseDeTropa.GuardiaDeElite:   // gorro de piel de medio metro y banda cruzada
                    e.Cilindro(Cabeza, 0.1f, 0.26f, V(0f, 0.21f, 0f), Negro, default, 10);
                    e.Esfera(Cabeza, 0.1f, V(0f, 0.34f, 0f), Negro);
                    e.Caja(Pecho, 0.035f, 0.34f, 0.02f, V(0f, -0.08f, 0.14f), Blanco, V(0f, 0f, 38f));
                    for (int s = -1; s <= 1; s += 2) e.Caja(Pecho, 0.12f, 0.035f, 0.13f, V(s * 0.17f, 0.12f, 0f), Laton, V(0f, 0f, s * -10f), 0.012f);
                    break;
                case ClaseDeTropa.Interrogador:   // silla plegada a la espalda y foco sobre el hombro
                    for (int s = -1; s <= 1; s += 2) e.Barra(Pecho, V(s * 0.14f, 0.16f, -0.16f), V(s * 0.14f, -0.36f, -0.26f), 0.015f, Metal);
                    e.Caja(Pecho, 0.31f, 0.11f, 0.025f, V(0f, 0.11f, -0.175f), Madera);
                    e.Caja(Pecho, 0.3f, 0.2f, 0.03f, V(0f, -0.14f, -0.22f), Madera, V(12f, 0f, 0f));
                    e.Barra(Pecho, V(-0.12f, 0f, -0.14f), V(-0.17f, 0.4f, 0.02f), 0.012f, GrisOscuro);
                    e.Cono(Pecho, 0.03f, 0.09f, 0.1f, V(-0.17f, 0.4f, 0.07f), Amarillo, V(95f, 0f, 0f), 10);
                    break;

                // ---------------------------------------------------------------- tripulaciones
                case ClaseDeTropa.Tanquista:   // anillo de eslabones de oruga en bandolera y periscopio
                    for (int i = 0; i < 18; i++)
                    {
                        float a = i * 20f, r = a * Mathf.Deg2Rad;
                        var p = Quaternion.Euler(0f, 0f, 24f) * V(Mathf.Cos(r) * 0.31f, Mathf.Sin(r) * 0.25f, 0f) + V(0f, -0.03f, 0f);
                        p.z = Mathf.Lerp(0.2f, 0.09f, Mathf.Pow(Mathf.Abs(Mathf.Cos(r)), 3f));
                        e.Caja(Pecho, 0.095f, 0.055f, 0.065f, p, i % 2 == 0 ? GrisOscuro : Metal, V(0f, 0f, 24f + a + 90f));
                    }
                    e.Barra(Pecho, V(-0.16f, 0f, -0.14f), V(-0.16f, 0.5f, -0.14f), 0.028f, OlivaOscuro);
                    e.Barra(Pecho, V(-0.16f, 0.5f, -0.15f), V(-0.16f, 0.5f, 0.04f), 0.028f, OlivaOscuro);
                    break;
                case ClaseDeTropa.PilotoDerribado:   // balsa redonda tras la cadera y casco blanco con visera
                    for (int i = 0; i < 14; i++)
                    {
                        float a = i * Mathf.PI * 2f / 14f, b = (i + 1) * Mathf.PI * 2f / 14f;
                        e.Barra(Cadera, V(Mathf.Cos(a) * 0.25f, -0.16f + Mathf.Sin(a) * 0.25f, -0.2f), V(Mathf.Cos(b) * 0.25f, -0.16f + Mathf.Sin(b) * 0.25f, -0.2f), 0.05f, i % 2 == 0 ? Amarillo : Naranja);
                    }
                    e.Esfera(Cabeza, 0.135f, V(0f, 0.065f, -0.01f), Blanco);
                    e.Caja(Cabeza, 0.2f, 0.055f, 0.05f, V(0f, 0.075f, 0.11f), Negro, V(-10f, 0f, 0f), 0.015f);
                    break;
                case ClaseDeTropa.ArtilleroDeAfuste:   // poste del afuste a la espalda y cajon de cinta
                    e.Cilindro(Pecho, 0.035f, 0.8f, V(0.08f, -0.05f, -0.17f), GrisOscuro, V(0f, 0f, 12f));
                    e.Cilindro(Pecho, 0.13f, 0.03f, V(0.16f, -0.45f, -0.17f), Metal, V(0f, 0f, 12f), 10);
                    e.Caja(Cadera, 0.2f, 0.17f, 0.12f, V(-0.2f, 0f, 0f), OlivaOscuro);
                    e.Caja(Cabeza, 0.17f, 0.08f, 0.19f, V(0f, 0.095f, -0.005f), Oliva, default, 0.035f);
                    break;
                case ClaseDeTropa.LanzadorDeCarga:   // contenedor de 80 cm con paracaidas enrollado
                    e.Caja(Pecho, 0.44f, 0.42f, 0.32f, V(0f, 0.02f, -0.31f), Caqui, default, 0.03f);
                    e.Caja(Pecho, 0.46f, 0.05f, 0.34f, V(0f, 0.02f, -0.31f), OlivaOscuro);
                    e.Cilindro(Pecho, 0.095f, 0.4f, V(0f, 0.31f, -0.31f), Naranja, V(0f, 0f, 90f), 10);
                    break;

                // ---------------------------------------------------------------- irregulares
                case ClaseDeTropa.VecinoArmado:   // chapa de cartel al pecho y horca a la espalda
                    e.Cilindro(Pecho, 0.16f, 0.025f, V(0f, -0.02f, 0.15f), Rojo, V(90f, 0f, 0f), 8);
                    e.Cilindro(Pecho, 0.11f, 0.03f, V(0f, -0.02f, 0.155f), Blanco, V(90f, 0f, 0f), 8);
                    e.Barra(Pecho, V(-0.06f, -0.42f, -0.16f), V(-0.06f, 0.5f, -0.16f), 0.014f, Madera);
                    e.Barra(Pecho, V(-0.18f, 0.5f, -0.16f), V(0.06f, 0.5f, -0.16f), 0.014f, Metal);
                    for (int s = -1; s <= 1; s++) e.Barra(Pecho, V(-0.06f + s * 0.12f, 0.5f, -0.16f), V(-0.06f + s * 0.12f, 0.68f, -0.16f), 0.012f, Metal);
                    break;
                case ClaseDeTropa.Guerrillero:   // poncho en rombo y panuelo con colas
                    e.Cono(Pecho, 0.34f, 0.07f, 0.13f, V(0f, 0.03f, 0f), Marron, default, 4);
                    e.Cono(Pecho, 0.22f, 0.075f, 0.05f, V(0f, 0.11f, 0f), Naranja, default, 4);
                    e.Cilindro(Cabeza, 0.1f, 0.045f, V(0f, 0.085f, 0f), Rojo);
                    e.Barra(Cabeza, V(0.03f, 0.08f, -0.09f), V(0.09f, -0.2f, -0.22f), 0.02f, Rojo);
                    e.Barra(Cabeza, V(-0.03f, 0.08f, -0.09f), V(-0.07f, -0.16f, -0.26f), 0.02f, Rojo);
                    break;
                case ClaseDeTropa.Mercenario:   // dos fusiles en X a la espalda y sombrero negro
                    for (int s = -1; s <= 1; s += 2)
                    {
                        e.Barra(Pecho, V(-s * 0.24f, -0.25f, -0.17f - s * 0.015f), V(s * 0.3f, 0.42f, -0.17f - s * 0.015f), 0.02f, GrisOscuro);
                        e.Caja(Pecho, 0.06f, 0.14f, 0.04f, V(-s * 0.2f, -0.2f, -0.17f - s * 0.015f), Madera, V(0f, 0f, -s * 39f));
                    }
                    e.Cilindro(Cabeza, 0.13f, 0.012f, V(0f, 0.095f, 0f), Negro, default, 10);
                    e.Cilindro(Cabeza, 0.075f, 0.075f, V(0f, 0.13f, 0f), Negro);
                    break;
                case ClaseDeTropa.Saboteador:   // media barrica puesta y su tapa de sombrero
                    e.Cono(Cadera, 0.18f, 0.21f, 0.2f, V(0f, 0.04f, 0f), Madera, default, 12);
                    e.Cono(Cadera, 0.21f, 0.18f, 0.18f, V(0f, 0.23f, 0f), Madera, default, 12);
                    e.Cilindro(Cadera, 0.212f, 0.025f, V(0f, 0.14f, 0f), GrisOscuro, default, 12);
                    e.Cilindro(Cabeza, 0.155f, 0.03f, V(0f, 0.12f, 0f), Madera, default, 12);
                    break;
                case ClaseDeTropa.Centinela:   // capote con capucha alta y campana a la cintura
                    e.Cono(Pecho, 0.2f, 0.085f, 0.18f, V(0f, 0.04f, 0f), Azul, default, 10);
                    e.Cono(Cabeza, 0.115f, 0.01f, 0.25f, V(0f, 0.19f, -0.035f), Azul, V(-12f, 0f, 0f), 8);
                    e.Cono(Cadera, 0.08f, 0.03f, 0.11f, V(0.22f, -0.08f, 0.02f), Laton);
                    e.Cilindro(Cadera, 0.17f, 0.03f, V(0f, 0.02f, 0f), Amarillo, default, 10);
                    break;
                case ClaseDeTropa.Recluta:   // casco olla hasta los ojos y petate al hombro
                    e.Cono(Cabeza, 0.19f, 0.12f, 0.12f, V(0f, 0.1f, 0f), Verde, default, 10);
                    e.Cilindro(Pecho, 0.095f, 0.7f, V(0.17f, 0.04f, -0.18f), Lona, V(0f, 0f, -7f), 10);
                    e.Cilindro(Cadera, 0.045f, 0.075f, V(-0.19f, -0.07f, 0.02f), Blanco);
                    break;
            }
        }

        static void Lazo(ConstructorDeEquipo e, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            e.Barra(Pecho, a, b, 0.024f, Laton, 4); e.Barra(Pecho, b, c, 0.024f, Laton, 4); e.Barra(Pecho, c, d, 0.024f, Laton, 4);
        }

        static void Rueda(ConstructorDeEquipo e, Vector3 centro, float radio)
        {
            for (int i = 0; i < 10; i++)
            {
                float a = i * Mathf.PI * 0.2f, b = (i + 1) * Mathf.PI * 0.2f;
                e.Barra(Pecho, centro + V(Mathf.Cos(a), Mathf.Sin(a), 0f) * radio, centro + V(Mathf.Cos(b), Mathf.Sin(b), 0f) * radio, 0.013f, Negro, 5);
            }
            e.Barra(Pecho, centro + V(-radio, 0f, 0f), centro + V(radio, 0f, 0f), 0.006f, Metal, 4);
            e.Barra(Pecho, centro + V(0f, -radio, 0f), centro + V(0f, radio, 0f), 0.006f, Metal, 4);
        }
    }
}
